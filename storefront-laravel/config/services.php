<?php

return [
    'erp' => [
        'base_url' => rtrim(env('ERP_BASE_URL', 'http://localhost:5000'), '/'),
        'timeout' => (int) env('ERP_TIMEOUT_SECONDS', 10),
    ],
];
