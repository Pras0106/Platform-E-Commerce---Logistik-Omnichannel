<?php

use App\Http\Controllers\StorefrontController;
use Illuminate\Support\Facades\Route;

Route::get('/', [StorefrontController::class, 'index'])->name('storefront.index');
Route::get('/products/{sku}', [StorefrontController::class, 'show'])->name('storefront.product');
Route::post('/products/{sku}/reviews', [StorefrontController::class, 'submitReview'])->name('storefront.review');
Route::post('/checkout', [StorefrontController::class, 'placeOrder'])->name('storefront.checkout');

Route::get('/vendor-cms', [StorefrontController::class, 'vendorCms'])->name('vendor.cms');
Route::post('/vendor-cms/products', [StorefrontController::class, 'storeVendorProduct'])->name('vendor.products.store');
