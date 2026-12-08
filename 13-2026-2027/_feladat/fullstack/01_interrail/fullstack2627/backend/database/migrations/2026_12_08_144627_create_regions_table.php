<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('region', function (Blueprint $table) {
            $table->increments('id');
            $table->string('name', 50)->unique();
            $table->text('description')->nullable();
            $table->string('flag_image')->nullable();
            $table->string('cover_image')->nullable();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('region');
    }
};
