<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('continuous_pass', function (Blueprint $table) {
            $table->unsignedInteger('pass_id')->primary();
            $table->foreign('pass_id')->references('id')->on('pass')->cascadeOnDelete();
            $table->unsignedSmallInteger('duration_days');
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE continuous_pass ADD CONSTRAINT continuous_pass_duration_days_check CHECK (duration_days > 0)');
    }

    public function down(): void
    {
        Schema::dropIfExists('continuous_pass');
    }
};
