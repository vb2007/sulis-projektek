<?php

namespace App\Http\Controllers;

use App\Http\Requests\StoreGlobalPassRequest;
use App\Http\Requests\UpdateGlobalPassRequest;
use App\Models\GlobalPass;

class GlobalPassController extends Controller
{
    /**
     * Display a listing of the resource.
     */
    public function index()
    {
        //
    }

    /**
     * Store a newly created resource in storage.
     */
    public function store(StoreGlobalPassRequest $request)
    {
        //
    }

    /**
     * Display the specified resource.
     */
    public function show(GlobalPass $globalPass)
    {
        //
    }

    /**
     * Update the specified resource in storage.
     */
    public function update(UpdateGlobalPassRequest $request, GlobalPass $globalPass)
    {
        //
    }

    /**
     * Remove the specified resource from storage.
     */
    public function destroy(GlobalPass $globalPass)
    {
        //
    }
}
