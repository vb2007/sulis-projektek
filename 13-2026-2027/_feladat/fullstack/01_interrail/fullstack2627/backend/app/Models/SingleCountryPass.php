<?php

namespace App\Models;

use Database\Factories\SingleCountryPassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class SingleCountryPass extends Model
{
    /** @use HasFactory<SingleCountryPassFactory> */
    use HasFactory;

    protected $table = 'single_country_pass';

    public $timestamps = false;

    protected $primaryKey = 'pass_id';

    public $incrementing = false;

    protected $fillable = ['pass_id', 'country_id'];

    public function pass(): BelongsTo
    {
        return $this->belongsTo(Pass::class);
    }

    public function country(): BelongsTo
    {
        return $this->belongsTo(Country::class);
    }
}
