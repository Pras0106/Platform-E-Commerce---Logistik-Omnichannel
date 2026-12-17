<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class RetailOrder extends Model
{
    protected $fillable = [
        'order_number',
        'customer_name',
        'shipping_address',
        'total_amount',
        'payment_status',
        'fulfillment_status',
        'tracking_number',
    ];

    protected $casts = [
        'total_amount' => 'decimal:2',
    ];

    public function items(): HasMany
    {
        return $this->hasMany(RetailOrderItem::class);
    }
}
