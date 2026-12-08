<?php

namespace App\Http\Controllers;

use App\Http\Requests\StorePassRequest;
use App\Http\Requests\UpdatePassRequest;
use App\Models\Pass;

class PassController extends Controller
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
    public function store(StorePassRequest $request)
    {
        //
    }

    /**
     * Display the specified resource.
     */
    public function show(Pass $pass)
    {
        //
    }

    /**
     * Update the specified resource in storage.
     */
    public function update(UpdatePassRequest $request, Pass $pass)
    {
        //
    }

    /**
     * Remove the specified resource from storage.
     */
    public function destroy(Pass $pass)
    {
        //
    }
}
