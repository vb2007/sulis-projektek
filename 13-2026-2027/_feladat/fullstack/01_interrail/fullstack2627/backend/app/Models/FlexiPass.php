<?php

namespace App\Models;

use Database\Factories\FlexiPassFactory;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;

class FlexiPass extends Model
{
    /** @use HasFactory<FlexiPassFactory> */
    use HasFactory;

    protected $table = 'flexi_pass';

    public $timestamps = false;

    protected $primaryKey = 'pass_id';

    public $incrementing = false;

    protected $fillable = ['pass_id', 'travel_days', 'validity_months'];

    public function pass(): BelongsTo
    {
        return $this->belongsTo(Pass::class);
    }
}
