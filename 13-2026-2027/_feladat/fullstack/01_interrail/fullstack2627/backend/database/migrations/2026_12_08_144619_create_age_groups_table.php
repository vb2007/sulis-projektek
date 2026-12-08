<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('age_group', function (Blueprint $table) {
            $table->increments('id');
            $table->string('name', 30)->unique();
            $table->unsignedTinyInteger('min_age')->nullable();
            $table->unsignedTinyInteger('max_age')->nullable();
            $table->decimal('discount_percent', 5, 2)->default(0);
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE age_group ADD CONSTRAINT age_group_max_age_check CHECK (max_age >= min_age)');
        DB::statement('ALTER TABLE age_group ADD CONSTRAINT age_group_discount_percent_check CHECK (discount_percent BETWEEN 0 AND 100)');
    }

    public function down(): void
    {
        Schema::dropIfExists('age_group');
    }
};
