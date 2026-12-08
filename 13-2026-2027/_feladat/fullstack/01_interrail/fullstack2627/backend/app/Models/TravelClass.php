<?php

namespace App\Models;

use Database\Factories\TravelClassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class TravelClass extends Model
{
    /** @use HasFactory<TravelClassFactory> */
    use HasFactory;

    protected $table = 'travel_class';

    public $timestamps = false;

    protected $fillable = ['name', 'price_multiplier'];

    public function passes(): HasMany
    {
        return $this->hasMany(Pass::class);
    }
}
