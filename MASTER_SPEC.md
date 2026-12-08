# PLOR / Projector Layout — master specification
Status: proposed requirements, not validated capabilities.
## Product
Offline Windows master controller, projector as extended display, Android phone as wireless capture and control pendant. Local Wi-Fi first; Bluetooth commands later. No mandatory paid services or additional electronic hardware. Epson model and native resolution unknown.
## Workflow
Capture → Ask → Model → Calculate → Optimize → Cut → Install.
Capture overlapping photographs room by room, surface by surface, optionally in chunks. Preserve original photos. Correct camera distortion and register images against measured control points. Ask targeted questions about missing measurements, orientation, material, thickness, stock sizes, framing, clearances, cutting method, kerf, factory edges and installation direction. Detect inconsistent measurements and request verification. Build lightweight dimensioned room model with walls, floors, ceilings, openings, angles and optional depth; never invent hidden geometry. Track measured/calculated/estimated/unknown provenance and uncertainty. Save historical framing, utilities and finished-surface layers. Verify hidden utility locations independently before drilling or cutting.
## Geometry and calibration
Separate building, room, surface, zone, stock and output coordinates. Store geometry in absolute physical units, independent of projector and appearance. Independent worksite and cutting-station calibration profiles. Photograph overlay, four-corner manual adjustment, printed markers, automatic camera feedback, saved station recovery. Use measured references and independent check points; do not infer metric scale from photos alone. Support translation, independent stretch, proportional scale, rotation, skew, corner and edge adjustment, pivot, offset, undo/redo, lock, coarse/fine jog and numeric entry. Phone controls update projection live; computer fallback. Gesture controls plus explicit buttons. Recalibrate when projector or material plane changes. Overlapping zones use common measured datums rather than cumulative offsets.
## Appearance
Original, solarize, negative, contrast, grayscale, threshold, edge/colored outlines, emboss, false color, brightness, gamma, channel gains, line width/color, intensity, blink, blank and surface compensation. Appearance changes never alter calibration. Projectors add light, not darkness.
## Fabrication
Calculate whole-room material quantities and panel geometry before batching. Optimize stock utilization, seam support, stagger, factory edges, grain, clearance, kerf, orientation, mirroring, corner relief, scrap reuse, costs, handling constraints and cut/install order. Support 4x8, 4x12 and custom stock; drywall first, other materials later. Full-room production preferred after verification; batch and individual modes available. Fixed cutting station with material stops, per-thickness calibration, numbered digital sheets, orientation labels, cut-by-cut phone controls, installation maps and first-piece verification. Distinguish finished boundary from tool centerline and waste side. Interior openings may require different tools. Projection is marking guidance, not machine guarding or a saw guide.
## Accuracy
Target projection ±1/16 inch, finished work ±1/8 inch; investigate discrepancies at 1/8 inch and require verification at 1/4 inch. These are provisional targets, not guaranteed results. Test 12, 48 and 96 inch distances, diagonals, independent check points, focus, distortion, repositioning, zone overlap and thickness changes. Do not claim accuracy until verified on physical equipment. Report actual residuals and calibration status.
## Reliability
Offline operation, local network pairing, authentication, connection recovery, autosave, backups, versioned project files, undo/redo, instant blank, fraction/metric input, clear operating instructions and guided first-run workflow. Preserve original project data and prevent accidental geometry changes.
## Future expansion
Cylindrical/conical surfaces, adjustable mesh, structured-light scanning, complex 3D surface reconstruction, surface vs chord distance, flat pattern development where possible. Output adapters for DXF, print, CNC scoring and AR. CNC hardware separate project with safety validation. AR precision unverified.
## Milestones
- [ ] Math kernel and automated geometry tests
- [ ] Windows projector output and manual alignment
- [ ] Local phone controls and image transfer
- [ ] Photo enhancements and saved calibration
- [ ] Multi-photo surface registration and capture guidance
- [ ] Dimensioned room model and adaptive questions
- [ ] Material takeoff and sheet optimization
- [ ] Cut sequence and installation maps
- [ ] Physical calibration and acceptance testing
- [ ] Curved surfaces and optional output integrations
