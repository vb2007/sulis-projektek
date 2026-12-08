<?php

namespace App\Models;

use Database\Factories\RegionFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class Region extends Model
{
    /** @use HasFactory<RegionFactory> */
    use HasFactory;

    protected $table = 'region';

    public $timestamps = false;

    protected $fillable = ['name', 'description', 'flag_image', 'cover_image'];

    public function countries(): HasMany
    {
        return $this->hasMany(Country::class);
    }

    public function globalPasses(): HasMany
    {
        return $this->hasMany(GlobalPass::class);
    }
}
