<?php

namespace App\Models;

use Database\Factories\PassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasOne;

class Pass extends Model
{
    /** @use HasFactory<PassFactory> */
    use HasFactory;

    protected $table = 'pass';

    public $timestamps = false;

    protected $fillable = ['price', 'travel_class_id', 'age_group_id'];

    public function travelClass(): BelongsTo
    {
        return $this->belongsTo(TravelClass::class);
    }

    public function ageGroup(): BelongsTo
    {
        return $this->belongsTo(AgeGroup::class);
    }

    public function flexiPass(): HasOne
    {
        return $this->hasOne(FlexiPass::class);
    }

    public function continuousPass(): HasOne
    {
        return $this->hasOne(ContinuousPass::class);
    }

    public function singleCountryPass(): HasOne
    {
        return $this->hasOne(SingleCountryPass::class);
    }

    public function globalPass(): HasOne
    {
        return $this->hasOne(GlobalPass::class);
    }
}
