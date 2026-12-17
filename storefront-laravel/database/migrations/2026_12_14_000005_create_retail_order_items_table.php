<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('retail_order_items', function (Blueprint $table) {
            $table->id();
            $table->foreignId('retail_order_id')->constrained('retail_orders')->cascadeOnDelete();
            $table->string('sku', 50);
            $table->integer('quantity');
            $table->decimal('unit_price', 15, 2);
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('retail_order_items');
    }
};
