<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('travel_class', function (Blueprint $table) {
            $table->increments('id');
            $table->string('name', 20)->unique();
            $table->decimal('price_multiplier', 4, 2)->default(1.00);
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE travel_class ADD CONSTRAINT travel_class_price_multiplier_check CHECK (price_multiplier > 0)');
    }

    public function down(): void
    {
        Schema::dropIfExists('travel_class');
    }
};
