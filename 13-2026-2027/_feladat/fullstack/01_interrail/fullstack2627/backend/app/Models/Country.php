<?php

namespace App\Models;

use Database\Factories\CountryFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Country extends Model
{
    /** @use HasFactory<CountryFactory> */
    use HasFactory;

    protected $table = 'country';

    public $timestamps = false;

    protected $fillable = ['name', 'description', 'flag_image', 'cover_image', 'region_id', 'price_category_id'];

    public function region(): BelongsTo
    {
        return $this->belongsTo(Region::class);
    }

    public function priceCategory(): BelongsTo
    {
        return $this->belongsTo(PriceCategory::class);
    }

    public function singleCountryPasses(): HasMany
    {
        return $this->hasMany(SingleCountryPass::class);
    }
}
