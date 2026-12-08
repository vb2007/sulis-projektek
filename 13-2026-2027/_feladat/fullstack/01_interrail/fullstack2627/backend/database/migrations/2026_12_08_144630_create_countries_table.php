<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('country', function (Blueprint $table) {
            $table->increments('id');
            $table->string('name', 60)->unique();
            $table->text('description')->nullable();
            $table->string('flag_image')->nullable();
            $table->string('cover_image')->nullable();
            $table->unsignedInteger('region_id');
            $table->unsignedInteger('price_category_id');
            $table->foreign('region_id')->references('id')->on('region')->restrictOnDelete();
            $table->foreign('price_category_id')->references('id')->on('price_category')->restrictOnDelete();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('country');
    }
};
