<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('pass', function (Blueprint $table) {
            $table->increments('id');
            $table->decimal('price', 8, 2);
            $table->unsignedInteger('travel_class_id');
            $table->unsignedInteger('age_group_id');
            $table->foreign('travel_class_id')->references('id')->on('travel_class')->restrictOnDelete();
            $table->foreign('age_group_id')->references('id')->on('age_group')->restrictOnDelete();
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE pass ADD CONSTRAINT pass_price_check CHECK (price >= 0)');
    }

    public function down(): void
    {
        Schema::dropIfExists('pass');
    }
};
