
import http from 'k6/http';
import { check, sleep } from 'k6';
import { Trend, Counter } from 'k6/metrics';
import exec from 'k6/execution';

// ============================================================
// 1. MOVELENS CONFIGURATION
// ============================================================

const BASE_URL = 'https://localhost:44319';

const EMAIL = 'YOUR_TEST_EMAIL';
const PASSWORD = 'YOUR_NEW_TEST_PASSWORD';

const GOVERNORATE_ID =
    'b1c9e3a0-3e2b-4e1a-8b1a-0e1a2b3c4d5e';

const MOOD = 1; // Family

if (
    EMAIL === 'YOUR_TEST_EMAIL' ||
    PASSWORD === 'YOUR_NEW_TEST_PASSWORD'
) {
    throw new Error(
        'Set your test account credentials in test.js.'
    );
}

// ============================================================
// 2. LOAD LEVELS
// Keep these windows synchronized with run-load-test.ps1
// ============================================================

const LOAD_LEVELS = [
    {
        key: '10',
        startMs: 20_000,
        endMs: 80_000,
        stableSeconds: 60,
    },
    {
        key: '50',
        startMs: 100_000,
        endMs: 160_000,
        stableSeconds: 60,
    },
];

// ============================================================
// 3. STAGE-SPECIFIC METRICS
// ============================================================

const stageMetrics = {};

for (const level of LOAD_LEVELS) {
    const key = level.key;

    stageMetrics[key] = {
        requests: new Counter(`requests_${key}_vus`),

        failures: new Counter(`failures_${key}_vus`),

        journeysStarted: new Counter(
            `journeys_started_${key}_vus`
        ),

        journeysCompleted: new Counter(
            `journeys_completed_${key}_vus`
        ),

        login: new Trend(`login_${key}_vus_ms`, true),

        home: new Trend(`home_${key}_vus_ms`, true),

        entertainment: new Trend(
            `entertainment_${key}_vus_ms`,
            true
        ),
    };
}

// ============================================================
// 4. STAGE DETECTION
// ============================================================

function getStableLoadLevel() {
    const elapsedMs =
        exec.instance.currentTestRunDuration;

    return LOAD_LEVELS.find(
        level =>
            elapsedMs >= level.startMs &&
            elapsedMs < level.endMs
    ) ?? null;
}

// ============================================================
// 5. RECORD REQUEST METRICS
// ============================================================

function recordRequest(level, endpoint, response, succeeded) {
    // Ignore ramp-up and ramp-down periods.
    if (!level) return;

    const metrics = stageMetrics[level.key];

    metrics.requests.add(1);

    metrics[endpoint].add(
        response.timings?.duration ?? 0
    );

    if (!succeeded) {
        metrics.failures.add(1);
    }
}

// ============================================================
// 6. LOAD TEST PROFILE
// ============================================================

export const options = {
    insecureSkipTLSVerify: true,

    // These statistics will be included for every Trend.
    summaryTrendStats: [
        'avg',
        'min',
        'med',
        'max',
        'p(90)',
        'p(95)',
        'p(99)',
        'count',
    ],

    stages: [
        // Stage 1: 10 Virtual Users
        { duration: '20s', target: 10 },
        { duration: '1m', target: 10 },

        // Stage 2: 50 Virtual Users
        { duration: '20s', target: 50 },
        { duration: '1m', target: 50 },

        // Ramp down
        { duration: '30s', target: 0 },
    ],
};

// ============================================================
// 7. USER JOURNEY
// Login -> Home -> Entertainment
// ============================================================

export default function () {

    // Classify this entire journey by its starting stage.
    const journeyLevel = getStableLoadLevel();

    if (journeyLevel) {
        stageMetrics[journeyLevel.key]
            .journeysStarted.add(1);
    }

    // --------------------------------------------------------
    // STEP 1: LOGIN
    // --------------------------------------------------------

    const loginResponse = http.post(
        `${BASE_URL}/api/auth/login`,
        JSON.stringify({
            email: EMAIL,
            password: PASSWORD,
        }),
        {
            headers: {
                'Content-Type': 'application/json',
            },
            tags: {
                name: 'POST /api/auth/login',
                journey_step: 'login',
            },
        }
    );

    const loginSucceeded = check(loginResponse, {
        'Login - HTTP 200': response =>
            response.status === 200,

        'Login - Success response': response => {
            try {
                return response.json('success') === true;
            } catch (_) {
                return false;
            }
        },

        'Login - Access token received': response => {
            try {
                return Boolean(
                    response.json('data.accessToken')
                );
            } catch (_) {
                return false;
            }
        },
    });

    recordRequest(
        journeyLevel,
        'login',
        loginResponse,
        loginSucceeded
    );

    if (!loginSucceeded) {
        return;
    }

    const accessToken =
        loginResponse.json('data.accessToken');

    const authParams = {
        headers: {
            Authorization: `Bearer ${accessToken}`,
        },
    };

    sleep(1);

    // --------------------------------------------------------
    // STEP 2: HOME
    // --------------------------------------------------------

    const homeResponse = http.get(
        `${BASE_URL}/api/home?governorateId=${GOVERNORATE_ID}`,
        {
            ...authParams,
            tags: {
                name: 'GET /api/home',
                journey_step: 'home',
            },
        }
    );

    const homeSucceeded = check(homeResponse, {
        'Home - HTTP 200': response =>
            response.status === 200,

        'Home - Success response': response => {
            try {
                return response.json('success') === true;
            } catch (_) {
                return false;
            }
        },
    });

    recordRequest(
        journeyLevel,
        'home',
        homeResponse,
        homeSucceeded
    );

    if (!homeSucceeded) {
        return;
    }

    sleep(1);

    // --------------------------------------------------------
    // STEP 3: ENTERTAINMENT BY MOOD
    // --------------------------------------------------------

    const entertainmentResponse = http.get(
        `${BASE_URL}/api/entertainment/places/by-mood?governorateId=${GOVERNORATE_ID}&mood=${MOOD}`,
        {
            ...authParams,
            tags: {
                name: 'GET /api/entertainment/places/by-mood',
                journey_step: 'entertainment',
            },
        }
    );

    const entertainmentSucceeded = check(
        entertainmentResponse,
        {
            'Entertainment - HTTP 200': response =>
                response.status === 200,

            'Entertainment - Success response': response => {
                try {
                    return response.json('success') === true;
                } catch (_) {
                    return false;
                }
            },
        }
    );

    recordRequest(
        journeyLevel,
        'entertainment',
        entertainmentResponse,
        entertainmentSucceeded
    );

    if (journeyLevel && entertainmentSucceeded) {
        stageMetrics[journeyLevel.key]
            .journeysCompleted.add(1);
    }

    sleep(2);
}

// ============================================================
// 8. EXPORT SUMMARY FOR POWERSHELL
// ============================================================

export function handleSummary(data) {
    return {
        'k6-summary.json': JSON.stringify(data, null, 2),

        stdout:
            '\nK6 results saved successfully to k6-summary.json.\n',
    };
}
