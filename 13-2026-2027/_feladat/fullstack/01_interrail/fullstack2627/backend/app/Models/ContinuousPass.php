<?php

namespace App\Models;

use Database\Factories\ContinuousPassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class ContinuousPass extends Model
{
    /** @use HasFactory<ContinuousPassFactory> */
    use HasFactory;

    protected $table = 'continuous_pass';

    public $timestamps = false;

    protected $primaryKey = 'pass_id';

    public $incrementing = false;

    protected $fillable = ['pass_id', 'duration_days'];

    public function pass(): BelongsTo
    {
        return $this->belongsTo(Pass::class);
    }
}
