<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('retail_orders', function (Blueprint $table) {
            $table->id();
            $table->string('order_number', 40)->unique();
            $table->string('customer_name', 100);
            $table->string('shipping_address', 255);
            $table->decimal('total_amount', 15, 2);
            $table->enum('payment_status', ['PENDING', 'PAID', 'FAILED'])->default('PENDING');
            $table->enum('fulfillment_status', ['UNFULFILLED', 'ALLOCATED', 'SHIPPED', 'DELIVERED'])->default('UNFULFILLED');
            $table->string('tracking_number', 40)->nullable();
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('retail_orders');
    }
};
