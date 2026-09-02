# Tiefen-Audit Gebäude T1–T10

Dieser Bericht prüft die 170 aktiven Gebäudesprites einzeln. Dateivollständigkeit ist kein S-Rating; `runtimeVerified` bleibt bis zum Unity-Gerätepass false.

**Ergebnis:** {'S': 0, 'A': 0, 'B': 3, 'C': 15, 'D': 152} · **markiert:** 170/170 · **Quality Gate:** `blocked-by-non-s-buildings`

Kontaktübersicht: `art/production/building-quality-contact-sheet.html`

Der isolierte Wall-Kandidat liegt unter `art/production/buildings-v4/REVIEW.md`; er ist nicht installiert und benötigt eine erneute Gesamtprüfung.

## Familienübersicht

| Familie | Ø DetailScore | Grade | schwächstes Tier | Nicht-S | Stagnierende Übergänge |
| --- | ---: | :---: | ---: | ---: | --- |
| Barracks | 0.340 | D | T1 | 10 | Barracks_t4, Barracks_t7 |
| Embassy | 0.321 | D | T1 | 10 | – |
| Farm | 0.292 | D | T1 | 10 | Farm_t3 |
| Headquarters | 0.457 | C | T1 | 10 | – |
| Hospital | 0.339 | D | T1 | 10 | Hospital_t3, Hospital_t4, Hospital_t6, Hospital_t7 |
| House | 0.292 | D | T1 | 10 | House_t3, House_t10 |
| Refinery | 0.295 | D | T1 | 10 | – |
| ResearchLab | 0.339 | D | T1 | 10 | ResearchLab_t3, ResearchLab_t4, ResearchLab_t6, ResearchLab_t7, ResearchLab_t8, ResearchLab_t9, ResearchLab_t10 |
| Sawmill | 0.292 | D | T1 | 10 | – |
| ShootingRange | 0.338 | D | T1 | 10 | ShootingRange_t6, ShootingRange_t7, ShootingRange_t8, ShootingRange_t9, ShootingRange_t10 |
| SteelMill | 0.296 | D | T1 | 10 | SteelMill_t3 |
| VehicleDepot | 0.334 | D | T1 | 10 | VehicleDepot_t2, VehicleDepot_t3, VehicleDepot_t4 |
| Wall_corner | 0.263 | D | T1 | 10 | Wall_corner_t2, Wall_corner_t3, Wall_corner_t4 |
| Wall_gate | 0.351 | D | T1 | 10 | Wall_gate_t2, Wall_gate_t4 |
| Wall_straight | 0.244 | D | T1 | 10 | – |
| Wall_tower | 0.271 | D | T1 | 10 | Wall_tower_t2, Wall_tower_t3, Wall_tower_t4 |
| Warehouse | 0.338 | D | T1 | 10 | Warehouse_t2, Warehouse_t4 |

## Markierte Einzelassets

| Asset | Grade | Score | Alpha | Palette | Kanten | Bedenken |
| --- | :---: | ---: | ---: | ---: | ---: | --- |
| `Barracks_t1` | D | 0.314 | 0.072 | 100 | 0.052 | excess-transparent-canvas, low-detail-density |
| `Barracks_t2` | D | 0.320 | 0.076 | 104 | 0.057 | excess-transparent-canvas, low-detail-density |
| `Barracks_t3` | D | 0.331 | 0.081 | 106 | 0.066 | excess-transparent-canvas, low-detail-density |
| `Barracks_t4` | D | 0.337 | 0.083 | 109 | 0.069 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Barracks_t5` | D | 0.336 | 0.085 | 121 | 0.063 | excess-transparent-canvas, low-detail-density |
| `Barracks_t6` | D | 0.343 | 0.088 | 123 | 0.067 | excess-transparent-canvas, low-detail-density |
| `Barracks_t7` | D | 0.348 | 0.092 | 127 | 0.069 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Barracks_t8` | D | 0.354 | 0.095 | 127 | 0.072 | excess-transparent-canvas, low-detail-density |
| `Barracks_t9` | D | 0.358 | 0.098 | 126 | 0.075 | excess-transparent-canvas, low-detail-density |
| `Barracks_t10` | C | 0.364 | 0.101 | 131 | 0.076 | excess-transparent-canvas |
| `Embassy_t1` | D | 0.291 | 0.057 | 78 | 0.044 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Embassy_t2` | D | 0.302 | 0.061 | 89 | 0.049 | excess-transparent-canvas, low-detail-density |
| `Embassy_t3` | D | 0.308 | 0.064 | 97 | 0.052 | excess-transparent-canvas, low-detail-density |
| `Embassy_t4` | D | 0.315 | 0.067 | 98 | 0.056 | excess-transparent-canvas, low-detail-density |
| `Embassy_t5` | D | 0.322 | 0.075 | 106 | 0.057 | excess-transparent-canvas, low-detail-density |
| `Embassy_t6` | D | 0.327 | 0.078 | 106 | 0.061 | excess-transparent-canvas, low-detail-density |
| `Embassy_t7` | D | 0.332 | 0.081 | 107 | 0.063 | excess-transparent-canvas, low-detail-density |
| `Embassy_t8` | D | 0.335 | 0.084 | 113 | 0.063 | excess-transparent-canvas, low-detail-density |
| `Embassy_t9` | D | 0.338 | 0.086 | 112 | 0.065 | excess-transparent-canvas, low-detail-density |
| `Embassy_t10` | D | 0.341 | 0.089 | 113 | 0.067 | excess-transparent-canvas, low-detail-density |
| `Farm_t1` | D | 0.271 | 0.035 | 85 | 0.030 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Farm_t2` | D | 0.276 | 0.037 | 89 | 0.033 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Farm_t3` | D | 0.280 | 0.038 | 93 | 0.035 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Farm_t4` | D | 0.286 | 0.040 | 100 | 0.039 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Farm_t5` | D | 0.290 | 0.049 | 100 | 0.040 | excess-transparent-canvas, low-detail-density |
| `Farm_t6` | D | 0.294 | 0.051 | 101 | 0.043 | excess-transparent-canvas, low-detail-density |
| `Farm_t7` | D | 0.300 | 0.055 | 106 | 0.046 | excess-transparent-canvas, low-detail-density |
| `Farm_t8` | D | 0.305 | 0.058 | 106 | 0.050 | excess-transparent-canvas, low-detail-density |
| `Farm_t9` | D | 0.307 | 0.060 | 108 | 0.050 | excess-transparent-canvas, low-detail-density |
| `Farm_t10` | D | 0.310 | 0.063 | 110 | 0.052 | excess-transparent-canvas, low-detail-density |
| `Headquarters_t1` | C | 0.377 | 0.138 | 94 | 0.091 | excess-transparent-canvas |
| `Headquarters_t2` | C | 0.388 | 0.143 | 98 | 0.097 | – |
| `Headquarters_t3` | C | 0.404 | 0.155 | 101 | 0.105 | – |
| `Headquarters_t4` | C | 0.416 | 0.166 | 104 | 0.110 | – |
| `Headquarters_t5` | C | 0.464 | 0.224 | 117 | 0.137 | – |
| `Headquarters_t6` | C | 0.475 | 0.234 | 117 | 0.144 | – |
| `Headquarters_t7` | C | 0.483 | 0.245 | 121 | 0.147 | – |
| `Headquarters_t8` | B | 0.509 | 0.260 | 138 | 0.163 | – |
| `Headquarters_t9` | B | 0.519 | 0.271 | 135 | 0.170 | – |
| `Headquarters_t10` | B | 0.533 | 0.282 | 133 | 0.180 | – |
| `Hospital_t1` | D | 0.310 | 0.071 | 92 | 0.051 | excess-transparent-canvas, low-detail-density |
| `Hospital_t2` | D | 0.323 | 0.075 | 99 | 0.060 | excess-transparent-canvas, low-detail-density |
| `Hospital_t3` | D | 0.327 | 0.078 | 104 | 0.062 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Hospital_t4` | D | 0.328 | 0.079 | 102 | 0.062 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Hospital_t5` | D | 0.337 | 0.084 | 121 | 0.062 | excess-transparent-canvas, low-detail-density |
| `Hospital_t6` | D | 0.338 | 0.087 | 114 | 0.064 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Hospital_t7` | D | 0.346 | 0.091 | 123 | 0.067 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Hospital_t8` | D | 0.353 | 0.094 | 125 | 0.071 | excess-transparent-canvas, low-detail-density |
| `Hospital_t9` | C | 0.363 | 0.098 | 130 | 0.076 | excess-transparent-canvas |
| `Hospital_t10` | C | 0.370 | 0.101 | 132 | 0.081 | excess-transparent-canvas |
| `House_t1` | D | 0.272 | 0.039 | 82 | 0.032 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `House_t2` | D | 0.275 | 0.041 | 83 | 0.034 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `House_t3` | D | 0.279 | 0.041 | 90 | 0.035 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `House_t4` | D | 0.282 | 0.043 | 92 | 0.037 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `House_t5` | D | 0.292 | 0.048 | 108 | 0.040 | excess-transparent-canvas, low-detail-density |
| `House_t6` | D | 0.297 | 0.049 | 114 | 0.042 | excess-transparent-canvas, low-detail-density |
| `House_t7` | D | 0.300 | 0.051 | 116 | 0.043 | excess-transparent-canvas, low-detail-density |
| `House_t8` | D | 0.303 | 0.053 | 117 | 0.045 | excess-transparent-canvas, low-detail-density |
| `House_t9` | D | 0.306 | 0.054 | 118 | 0.046 | excess-transparent-canvas, low-detail-density |
| `House_t10` | D | 0.309 | 0.056 | 120 | 0.048 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Refinery_t1` | D | 0.265 | 0.032 | 72 | 0.029 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Refinery_t2` | D | 0.275 | 0.036 | 81 | 0.033 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Refinery_t3` | D | 0.282 | 0.039 | 88 | 0.036 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Refinery_t4` | D | 0.287 | 0.043 | 93 | 0.039 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Refinery_t5` | D | 0.296 | 0.049 | 98 | 0.042 | excess-transparent-canvas, low-detail-density |
| `Refinery_t6` | D | 0.300 | 0.051 | 103 | 0.043 | excess-transparent-canvas, low-detail-density |
| `Refinery_t7` | D | 0.304 | 0.054 | 102 | 0.046 | excess-transparent-canvas, low-detail-density |
| `Refinery_t8` | D | 0.308 | 0.056 | 107 | 0.047 | excess-transparent-canvas, low-detail-density |
| `Refinery_t9` | D | 0.315 | 0.059 | 112 | 0.049 | excess-transparent-canvas, low-detail-density |
| `Refinery_t10` | D | 0.318 | 0.061 | 113 | 0.050 | excess-transparent-canvas, low-detail-density |
| `ResearchLab_t1` | D | 0.311 | 0.074 | 90 | 0.052 | excess-transparent-canvas, low-detail-density |
| `ResearchLab_t2` | D | 0.324 | 0.080 | 99 | 0.060 | excess-transparent-canvas, low-detail-density |
| `ResearchLab_t3` | D | 0.329 | 0.083 | 100 | 0.063 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t4` | D | 0.330 | 0.083 | 101 | 0.064 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t5` | D | 0.341 | 0.088 | 108 | 0.066 | excess-transparent-canvas, low-detail-density |
| `ResearchLab_t6` | D | 0.344 | 0.090 | 108 | 0.066 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t7` | D | 0.346 | 0.092 | 105 | 0.067 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t8` | D | 0.351 | 0.094 | 107 | 0.070 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t9` | D | 0.353 | 0.096 | 106 | 0.070 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ResearchLab_t10` | D | 0.357 | 0.098 | 105 | 0.072 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Sawmill_t1` | D | 0.265 | 0.037 | 74 | 0.028 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Sawmill_t2` | D | 0.274 | 0.041 | 80 | 0.031 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Sawmill_t3` | D | 0.279 | 0.044 | 82 | 0.034 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `Sawmill_t4` | D | 0.285 | 0.047 | 90 | 0.036 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t5` | D | 0.295 | 0.052 | 92 | 0.043 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t6` | D | 0.298 | 0.053 | 98 | 0.043 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t7` | D | 0.301 | 0.054 | 97 | 0.045 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t8` | D | 0.303 | 0.054 | 98 | 0.046 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t9` | D | 0.306 | 0.055 | 101 | 0.047 | excess-transparent-canvas, low-detail-density |
| `Sawmill_t10` | D | 0.310 | 0.056 | 105 | 0.049 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t1` | D | 0.309 | 0.070 | 83 | 0.054 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t2` | D | 0.321 | 0.077 | 93 | 0.060 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t3` | D | 0.324 | 0.081 | 95 | 0.063 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t4` | D | 0.334 | 0.086 | 100 | 0.066 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t5` | D | 0.340 | 0.089 | 108 | 0.067 | excess-transparent-canvas, low-detail-density |
| `ShootingRange_t6` | D | 0.344 | 0.091 | 107 | 0.069 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ShootingRange_t7` | D | 0.346 | 0.093 | 107 | 0.070 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ShootingRange_t8` | D | 0.352 | 0.094 | 112 | 0.073 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ShootingRange_t9` | D | 0.354 | 0.096 | 113 | 0.073 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `ShootingRange_t10` | D | 0.356 | 0.098 | 110 | 0.074 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `SteelMill_t1` | D | 0.270 | 0.036 | 63 | 0.033 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `SteelMill_t2` | D | 0.279 | 0.040 | 75 | 0.037 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `SteelMill_t3` | D | 0.279 | 0.041 | 77 | 0.037 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `SteelMill_t4` | D | 0.286 | 0.044 | 85 | 0.038 | tiny-readable-silhouette, excess-transparent-canvas, low-detail-density |
| `SteelMill_t5` | D | 0.295 | 0.049 | 92 | 0.042 | excess-transparent-canvas, low-detail-density |
| `SteelMill_t6` | D | 0.299 | 0.051 | 94 | 0.044 | excess-transparent-canvas, low-detail-density |
| `SteelMill_t7` | D | 0.307 | 0.053 | 109 | 0.046 | excess-transparent-canvas, low-detail-density |
| `SteelMill_t8` | D | 0.310 | 0.055 | 109 | 0.048 | excess-transparent-canvas, low-detail-density |
| `SteelMill_t9` | D | 0.317 | 0.059 | 121 | 0.050 | excess-transparent-canvas, low-detail-density |
| `SteelMill_t10` | D | 0.319 | 0.060 | 115 | 0.052 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t1` | D | 0.312 | 0.075 | 76 | 0.057 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `VehicleDepot_t2` | D | 0.316 | 0.076 | 80 | 0.059 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `VehicleDepot_t3` | D | 0.320 | 0.078 | 87 | 0.061 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `VehicleDepot_t4` | D | 0.323 | 0.079 | 92 | 0.063 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `VehicleDepot_t5` | D | 0.335 | 0.086 | 108 | 0.066 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t6` | D | 0.337 | 0.088 | 108 | 0.066 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t7` | D | 0.341 | 0.091 | 110 | 0.069 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t8` | D | 0.347 | 0.094 | 115 | 0.071 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t9` | D | 0.349 | 0.097 | 113 | 0.073 | excess-transparent-canvas, low-detail-density |
| `VehicleDepot_t10` | D | 0.354 | 0.100 | 117 | 0.075 | excess-transparent-canvas |
| `Wall_corner_t1` | D | 0.253 | 0.034 | 60 | 0.020 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t2` | D | 0.256 | 0.034 | 60 | 0.021 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_corner_t3` | D | 0.259 | 0.035 | 66 | 0.023 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_corner_t4` | D | 0.264 | 0.037 | 71 | 0.025 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_corner_t5` | D | 0.263 | 0.048 | 50 | 0.028 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t6` | D | 0.264 | 0.050 | 52 | 0.028 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t7` | D | 0.266 | 0.051 | 51 | 0.029 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t8` | D | 0.265 | 0.053 | 50 | 0.028 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t9` | D | 0.269 | 0.054 | 51 | 0.031 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_corner_t10` | D | 0.269 | 0.056 | 51 | 0.030 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_gate_t1` | D | 0.322 | 0.079 | 78 | 0.053 | excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_gate_t2` | D | 0.325 | 0.079 | 87 | 0.053 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Wall_gate_t3` | D | 0.332 | 0.084 | 91 | 0.057 | excess-transparent-canvas, low-detail-density |
| `Wall_gate_t4` | D | 0.339 | 0.086 | 98 | 0.059 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Wall_gate_t5` | D | 0.355 | 0.117 | 102 | 0.069 | excess-transparent-canvas, low-detail-density |
| `Wall_gate_t6` | C | 0.363 | 0.121 | 112 | 0.073 | excess-transparent-canvas, low-detail-density |
| `Wall_gate_t7` | C | 0.367 | 0.125 | 109 | 0.075 | – |
| `Wall_gate_t8` | C | 0.368 | 0.128 | 109 | 0.075 | – |
| `Wall_gate_t9` | C | 0.369 | 0.131 | 109 | 0.075 | low-detail-density |
| `Wall_gate_t10` | C | 0.376 | 0.134 | 109 | 0.079 | – |
| `Wall_straight_t1` | D | 0.231 | 0.018 | 48 | 0.015 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t2` | D | 0.236 | 0.019 | 57 | 0.017 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t3` | D | 0.239 | 0.020 | 61 | 0.017 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t4` | D | 0.247 | 0.022 | 70 | 0.018 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t5` | D | 0.238 | 0.031 | 46 | 0.021 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t6` | D | 0.246 | 0.033 | 48 | 0.023 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t7` | D | 0.244 | 0.035 | 50 | 0.024 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t8` | D | 0.249 | 0.036 | 47 | 0.025 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t9` | D | 0.250 | 0.038 | 49 | 0.025 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_straight_t10` | D | 0.255 | 0.040 | 51 | 0.027 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_tower_t1` | D | 0.257 | 0.029 | 70 | 0.026 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density |
| `Wall_tower_t2` | D | 0.258 | 0.029 | 72 | 0.026 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_tower_t3` | D | 0.260 | 0.029 | 71 | 0.027 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_tower_t4` | D | 0.262 | 0.030 | 77 | 0.027 | tiny-readable-silhouette, excess-transparent-canvas, low-material-variety, low-detail-density, tier-silhouette-stagnation |
| `Wall_tower_t5` | D | 0.275 | 0.047 | 85 | 0.033 | excess-transparent-canvas, low-detail-density |
| `Wall_tower_t6` | D | 0.276 | 0.049 | 88 | 0.032 | excess-transparent-canvas, low-detail-density |
| `Wall_tower_t7` | D | 0.276 | 0.050 | 88 | 0.032 | excess-transparent-canvas, low-detail-density |
| `Wall_tower_t8` | D | 0.278 | 0.051 | 88 | 0.033 | excess-transparent-canvas, low-detail-density |
| `Wall_tower_t9` | D | 0.280 | 0.053 | 90 | 0.034 | excess-transparent-canvas, low-detail-density |
| `Wall_tower_t10` | D | 0.282 | 0.054 | 88 | 0.036 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t1` | D | 0.319 | 0.080 | 87 | 0.060 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t2` | D | 0.322 | 0.080 | 91 | 0.062 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Warehouse_t3` | D | 0.329 | 0.085 | 96 | 0.064 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t4` | D | 0.333 | 0.087 | 101 | 0.065 | excess-transparent-canvas, low-detail-density, tier-silhouette-stagnation |
| `Warehouse_t5` | D | 0.336 | 0.092 | 95 | 0.068 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t6` | D | 0.336 | 0.095 | 90 | 0.069 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t7` | D | 0.344 | 0.100 | 96 | 0.072 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t8` | D | 0.348 | 0.104 | 102 | 0.074 | excess-transparent-canvas, low-detail-density |
| `Warehouse_t9` | D | 0.359 | 0.110 | 107 | 0.079 | excess-transparent-canvas |
| `Warehouse_t10` | D | 0.359 | 0.114 | 111 | 0.079 | excess-transparent-canvas |

## Überarbeitungsreihenfolge

1. Alle markierten Nicht-S-Assets nach Familie bündeln; pro Familie zuerst Silhouette und Materialkontrast korrigieren.
2. T8–T10 nicht nur höher machen: neue Primärform, ein großes thematisches Landmark und asymmetrische Sekundärdetails.
3. T1–T3 auf klare, reduzierte Formen trimmen, damit der Fortschritt als Material-/Funktionssprung lesbar bleibt.
4. Nach jedem Familienpass die Reihe erneut auditieren und danach in Unity mit festem Iso-Winkel prüfen.
