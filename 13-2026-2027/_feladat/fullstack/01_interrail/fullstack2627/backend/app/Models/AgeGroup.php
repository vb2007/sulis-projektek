<?php

namespace App\Models;

use Database\Factories\AgeGroupFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\HasMany;

class AgeGroup extends Model
{
    /** @use HasFactory<AgeGroupFactory> */
    use HasFactory;

    protected $table = 'age_group';

    public $timestamps = false;

    protected $fillable = ['name', 'min_age', 'max_age', 'discount_percent'];

    public function passes(): HasMany
    {
        return $this->hasMany(Pass::class);
    }
}
