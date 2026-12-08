<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('single_country_pass', function (Blueprint $table) {
            $table->unsignedInteger('pass_id')->primary();
            $table->foreign('pass_id')->references('id')->on('pass')->cascadeOnDelete();
            $table->unsignedInteger('country_id');
            $table->foreign('country_id')->references('id')->on('country')->restrictOnDelete();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('single_country_pass');
    }
};
