<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('price_category', function (Blueprint $table) {
            $table->increments('id');
            $table->char('code', 1)->unique();
            $table->decimal('base_price', 8, 2);
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE price_category ADD CONSTRAINT price_category_base_price_check CHECK (base_price >= 0)');
    }

    public function down(): void
    {
        Schema::dropIfExists('price_category');
    }
};
