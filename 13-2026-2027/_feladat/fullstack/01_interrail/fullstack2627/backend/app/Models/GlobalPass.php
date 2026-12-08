<?php

namespace App\Models;

use Database\Factories\GlobalPassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class GlobalPass extends Model
{
    /** @use HasFactory<GlobalPassFactory> */
    use HasFactory;

    protected $table = 'global_pass';

    public $timestamps = false;

    protected $primaryKey = 'pass_id';

    public $incrementing = false;

    protected $fillable = ['pass_id', 'region_id'];

    public function pass(): BelongsTo
    {
        return $this->belongsTo(Pass::class);
    }

    public function region(): BelongsTo
    {
        return $this->belongsTo(Region::class);
    }
}
