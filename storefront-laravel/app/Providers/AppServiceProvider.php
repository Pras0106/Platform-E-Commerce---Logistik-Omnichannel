<?php

namespace App\Providers;

use App\Services\WarehouseErpClient;
use Illuminate\Support\ServiceProvider;

class AppServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(WarehouseErpClient::class, function () {
            return new WarehouseErpClient();
        });
    }

    public function boot(): void
    {
        //
    }
}
