<?php

namespace App\Http\Controllers\Api;

use App\Http\Controllers\Controller;
use App\Models\Vendor;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Str;

class VendorController extends Controller
{
    public function index(): JsonResponse
    {
        $vendors = Vendor::query()
            ->withCount('products')
            ->orderBy('name')
            ->get();

        return response()->json(['data' => $vendors]);
    }

    public function store(Request $request): JsonResponse
    {
        $validated = $request->validate([
            'name' => ['required', 'string', 'max:150'],
            'slug' => ['nullable', 'string', 'max:150', 'unique:vendors,slug'],
            'contact_email' => ['required', 'email', 'max:150'],
            'status' => ['nullable', 'in:ACTIVE,SUSPENDED'],
        ]);

        $vendor = Vendor::create([
            'name' => $validated['name'],
            'slug' => $validated['slug'] ?? Str::slug($validated['name']),
            'contact_email' => $validated['contact_email'],
            'status' => $validated['status'] ?? 'ACTIVE',
        ]);

        return response()->json(['data' => $vendor], 201);
    }
}
