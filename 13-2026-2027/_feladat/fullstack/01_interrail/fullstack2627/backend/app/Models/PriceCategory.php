<?php

namespace App\Models;

use Database\Factories\PriceCategoryFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class PriceCategory extends Model
{
    /** @use HasFactory<PriceCategoryFactory> */
    use HasFactory;

    protected $table = 'price_category';

    public $timestamps = false;

    protected $fillable = ['code', 'base_price'];

    public function countries(): HasMany
    {
        return $this->hasMany(Country::class);
    }
}
