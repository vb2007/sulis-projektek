<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('global_pass', function (Blueprint $table) {
            $table->unsignedInteger('pass_id')->primary();
            $table->foreign('pass_id')->references('id')->on('pass')->cascadeOnDelete();
            $table->unsignedInteger('region_id');
            $table->foreign('region_id')->references('id')->on('region')->restrictOnDelete();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('global_pass');
    }
};
