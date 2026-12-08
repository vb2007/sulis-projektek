<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('flexi_pass', function (Blueprint $table) {
            $table->unsignedInteger('pass_id')->primary();
            $table->foreign('pass_id')->references('id')->on('pass')->cascadeOnDelete();
            $table->unsignedTinyInteger('travel_days');
            $table->unsignedTinyInteger('validity_months');
        });

        // Blueprint has no CHECK support
        DB::statement('ALTER TABLE flexi_pass ADD CONSTRAINT flexi_pass_travel_days_check CHECK (travel_days > 0)');
        DB::statement('ALTER TABLE flexi_pass ADD CONSTRAINT flexi_pass_validity_months_check CHECK (validity_months > 0)');
    }

    public function down(): void
    {
        Schema::dropIfExists('flexi_pass');
    }
};
