# AUD-001 · Контракты MCP на fd03a7f

Статическая инвентаризация для #2. Ссылки указывают на начало атрибута в серверной обёртке. Для каждой строки сопоставлены Name, Title, наличие Description, флаги, внешние имена аргументов C# и тип возврата. Знак ? означает значение по умолчанию в сигнатуре. Служебные progress и CancellationToken опущены. Вложенные DTO и итоговая JSON Schema требуют отдельной сверки.

R = ReadOnly, D = Destructive, I = Idempotent, O = OpenWorld. Приведены только true. При включённом режиме чтения фильтр допускает только R с учётом выбранных групп (Hosting/Toolsets.cs, 25–76). D не является квитанцией согласия. Текст означает string или Task&lt;string&gt;, включая сериализованные данные. MCP означает Task&lt;CallToolResult&gt;. Для всех строк действуют общие фильтры и преобразование схемы из Hosting/ServerSetup.cs, 34–54. Ошибки также следует считать данными клиента.

Для каждой строки остаются непроверенными фактические эффекты COM, права на конкретный документ, разрешение путей, наличие независимого согласия, содержание результатов и смысл всех подсказок. Не выводить эти свойства из имени аргумента или R. Приоритет ручной приёмки определён в SECURITY-CHECKLIST.md.


## assembly (15)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [asm_bom](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L196) · 196 | Bill of materials (data) | I | levels?, path?, overwrite?, doc? | текст |
| [asm_component_list](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L86) · 86 | List components | RI | allLevels?, limit?, offset?, doc? | текст |
| [asm_component_move](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L116) · 116 | Move component | – | component, translateMm?, rotation?, absolute?, doc? | текст |
| [asm_component_set](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L97) · 97 | Set component state | I | component, @fixed?, suppressed?, resolved?, visible?, configuration?, doc? | текст |
| [asm_explode](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L210) · 210 | Exploded view | – | steps, collapse?, doc? | текст |
| [asm_fastener](../../src/SolidWorksMcp.Server/Tools/HardwareTools.cs#L32) · 32 | Fasten screws | – | size, holes, lengthMm?, standard?, washer?, nut?, folder?, doc? | текст |
| [asm_insert](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L22) · 22 | Insert component | – | path, originMm?, rotation?, configuration?, @fixed?, keepOnFailure?, doc? | текст |
| [asm_interference](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L132) · 132 | Interference check | RI | components?, includeCoincident?, doc? | текст |
| [asm_mate_add](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L42) · 42 | Add mate | – | type, a, b, c?, d?, plane?, alignment?, flip?, distanceMm?, angleDeg?, minMm?, maxMm?, minDeg?, maxDeg?, ratio?, pitchMm?, keepOnFailure?, doc? | текст |
| [asm_mate_list](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L76) · 76 | List mates | RI | limit?, offset?, doc? | текст |
| [asm_part_new](../../src/SolidWorksMcp.Server/Tools/TopDownTools.cs#L17) · 17 | New part in assembly | – | name, face?, depthMm?, reverse?, folder?, doc? | текст |
| [asm_pattern](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L162) · 162 | Pattern / mirror components | – | kind, components, count?, spacingMm?, direction?, directionRef?, direction2?, count2?, spacing2Mm?, axis?, totalAngleDeg?, equalSpacing?, plane?, oppositeHand?, suffix?, folder?, keepOnFailure?, doc? | текст |
| [asm_replace](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L143) · 143 | Replace component | D | component, path, allInstances?, reattachMates?, configuration?, doc? | текст |
| [asm_structure](../../src/SolidWorksMcp.Server/Tools/AssemblyTools.cs#L224) · 224 | Form or dissolve subassembly | – | kind, components, saveTo?, doc? | текст |
| [hardware_part](../../src/SolidWorksMcp.Server/Tools/HardwareTools.cs#L18) · 18 | Standard part | I | standard, size, lengthMm?, folder? | текст |

## automation (1)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [vba_run](../../src/SolidWorksMcp.Server/Tools/AutomationTools.cs#L15) · 15 | Run VBA (last resort) | DO | code, timeoutS?, doc? | текст |

## bodies (15)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [body_combine](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L55) · 55 | Combine bodies | – | main, tools, operation, keepOnFailure?, doc? | текст |
| [body_delete](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L43) · 43 | Delete/keep bodies | D | bodies, mode?, keepOnFailure?, doc? | текст |
| [body_move](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L25) · 25 | Move/copy bodies | – | bodies, translateMm?, rotate?, copies?, keepOnFailure?, doc? | текст |
| [body_save](../../src/SolidWorksMcp.Server/Tools/TopDownTools.cs#L45) · 45 | Save bodies as parts | – | bodies?, assembly?, names?, prefix?, folder?, doc? | текст |
| [body_split](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L69) · 69 | Split body | – | tool, body?, keepOnFailure?, doc? | текст |
| [face_edit](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L211) · 211 | Edit faces directly | – | op, faces, heal?, distanceMm?, translateMm?, name?, keepOnFailure?, doc? | текст |
| [part_derive](../../src/SolidWorksMcp.Server/Tools/TopDownTools.cs#L61) · 61 | Derived part | – | kind, path?, plane?, newPath?, breakLink?, doc? | текст |
| [surface_extrude](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L83) · 83 | Extruded surface | – | depthMm, direction?, bothSides?, sketch?, keepOnFailure?, doc? | текст |
| [surface_fill](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L128) · 128 | Filled surface | – | edges, continuity?, merge?, solid?, keepOnFailure?, doc? | текст |
| [surface_knit](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L184) · 184 | Knit surfaces | – | surfaces, trySolid?, keepOnFailure?, doc? | текст |
| [surface_offset](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L171) · 171 | Offset surface | – | faces, distanceMm, flip?, keepOnFailure?, doc? | текст |
| [surface_planar](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L116) · 116 | Planar surface | – | edges?, sketch?, keepOnFailure?, doc? | текст |
| [surface_revolve](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L100) · 100 | Revolved surface | – | angleDeg?, axis?, sketch?, keepOnFailure?, doc? | текст |
| [surface_thicken](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L196) · 196 | Thicken surface | – | surface, thicknessMm, side?, keepOnFailure?, doc? | текст |
| [surface_trim](../../src/SolidWorksMcp.Server/Tools/BodyTools.cs#L146) · 146 | Trim, extend or untrim surfaces | – | kind, tool?, surfaces?, keepAt?, removeAt?, edges?, faces?, distanceMm?, linear?, edge?, keepOnFailure?, doc? | текст |

## documents (10)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [doc_activate](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L34) · 34 | Activate document | I | doc, allowEdit? | текст |
| [doc_close](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L74) · 74 | Close document | D | save?, discard?, doc? | текст |
| [doc_list](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L28) · 28 | List documents | RI | – | текст |
| [doc_new](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L16) · 16 | New document | – | type?, units?, template?, name? | текст |
| [doc_open](../../src/SolidWorksMcp.Server/Tools/OpenTools.cs#L15) · 15 | Open or import a file | – | path, readOnly?, configuration? | текст |
| [doc_pack](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L55) · 55 | Pack and Go | D | folder?, prefix?, suffix?, includeDrawings?, flatten?, overwrite?, doc? | текст |
| [doc_rebuild](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L129) · 129 | Rebuild document | I | force?, doc? | текст |
| [doc_save](../../src/SolidWorksMcp.Server/Tools/DocumentTools.cs#L43) · 43 | Save document | D | mode?, path?, overwrite?, doc? | текст |
| [doc_undo](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L139) · 139 | Undo | D | steps?, doc? | текст |
| [doc_units_set](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L150) · 150 | Set document units | I | units, doc? | текст |

## drawing (16)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [drw_annotation_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L200) · 200 | Drawing annotation | – | kind, view, at?, atMm?, label?, roughness?, finish?, characteristic?, tolerance?, diameter?, material?, datums?, weld?, size?, length?, side?, allAround?, field?, doc? | текст |
| [drw_bom_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L253) · 253 | Bill of materials | – | view, atMm?, template?, doc? | текст |
| [drw_center_marks](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L264) · 264 | Center marks | – | views?, doc? | текст |
| [drw_dimension_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L173) · 173 | Drawing dimension | – | view, a, b?, kind?, textAtMm?, doc? | текст |
| [drw_dimensions_auto](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L163) · 163 | Insert model dimensions | – | views?, doc? | текст |
| [drw_info](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L274) · 274 | Drawing info | RI | doc? | текст |
| [drw_note_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L188) · 188 | Drawing note | – | text, atMm, heightMm?, view?, doc? | текст |
| [drw_sheet_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L47) · 47 | Add drawing sheet | – | name?, size?, orientation?, widthMm?, heightMm?, scale?, projection?, format?, doc? | текст |
| [drw_sheet_setup](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L26) · 26 | Drawing sheet setup | I | size?, orientation?, widthMm?, heightMm?, scale?, projection?, format?, sheet?, doc? | текст |
| [drw_table_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L233) · 233 | Hole, revision or cut-list table | – | kind, view?, origin?, face?, revisions?, atMm?, template?, doc? | текст |
| [drw_view_add](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L67) · 67 | Flat-pattern or auxiliary view | – | kind, model?, parent?, edge?, atMm?, scale?, bendLines?, label?, doc? | текст |
| [drw_view_detail](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L148) · 148 | Detail view | – | parent, centerMm, radiusMm, scale?, label?, atMm?, doc? | текст |
| [drw_view_edit](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L87) · 87 | Break view / broken-out section | – | kind, view, lines?, fromMm?, toMm?, style?, centerMm?, radiusMm?, depthMm?, doc? | текст |
| [drw_view_projected](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L122) · 122 | Projected view | – | parent, direction, doc? | текст |
| [drw_view_section](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L133) · 133 | Section view | – | parent, lineStartMm, lineEndMm, label?, atMm?, doc? | текст |
| [drw_views_standard](../../src/SolidWorksMcp.Server/Tools/DrawingTools.cs#L109) · 109 | Standard drawing views | – | model, views?, scale?, doc? | текст |

## export (2)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [model_export](../../src/SolidWorksMcp.Server/Tools/ExportTools.cs#L16) · 16 | Export (STEP, STL, PDF, ...) | D | path, format?, stepAp?, stlBinary?, stlQuality?, stlDeviationMm?, stlAngleDeg?, overwrite?, doc? | текст |
| [model_export_all](../../src/SolidWorksMcp.Server/Tools/ExportTools.cs#L40) · 40 | Release package (batch export) | D | formats?, folder?, overwrite?, stepAp?, doc? | текст |

## features (30)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [dimension_list](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L87) · 87 | List dimensions | RI | feature?, sketch?, limit?, offset?, doc? | текст |
| [dimension_set](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L99) · 99 | Set dimensions | I | values, configs?, doc? | текст |
| [dimension_tolerance_set](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L111) · 111 | Set dimension tolerances | I | tolerances, doc? | текст |
| [feature_chamfer](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L46) · 46 | Chamfer | – | edges, distanceMm, type?, distance2Mm?, angleDeg?, flip?, name?, keepOnFailure?, doc? | текст |
| [feature_deform](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L220) · 220 | Wrap, dome, indent | – | kind, sketch?, faces?, type?, depthMm?, reverse?, elliptical?, body?, tool?, clearanceMm?, cut?, name?, keepOnFailure?, doc? | текст |
| [feature_delete](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L28) · 28 | Delete features | D | features, deleteChildren?, deleteAbsorbed?, dryRun?, doc? | текст |
| [feature_draft](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L92) · 92 | Draft faces | – | faces, neutral, angleDeg, flip?, name?, keepOnFailure?, doc? | текст |
| [feature_extrude](../../src/SolidWorksMcp.Server/Tools/FeatureTools.cs#L16) · 16 | Extrude (boss or cut) | – | depthMm?, end?, cut?, direction?, sketch?, merge?, draftDeg?, draftOutward?, name?, keepOnFailure?, doc? | текст |
| [feature_fillet](../../src/SolidWorksMcp.Server/Tools/FeatureTools.cs#L40) · 40 | Fillet | – | radiusMm?, edges?, faces?, kind?, faces2?, centerFaces?, radiiMm?, startAt?, propagate?, name?, keepOnFailure?, doc? | текст |
| [feature_helix](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L67) · 67 | Helix / spiral | – | definedBy?, pitchMm?, revolutions?, heightMm?, sketch?, startAngleDeg?, clockwise?, reverse?, taperDeg?, name?, keepOnFailure?, doc? | текст |
| [feature_hole](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L86) · 86 | Hole Wizard holes | – | points, type?, diameterMm?, size?, end?, depthMm?, fit?, standard?, face?, name?, keepOnFailure?, doc? | текст |
| [feature_info](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L18) · 18 | Feature details | RI | feature, doc? | текст |
| [feature_loft](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L47) · 47 | Loft (boss or cut) | – | profiles, guides?, cut?, closed?, merge?, name?, keepOnFailure?, doc? | текст |
| [feature_mirror](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L204) · 204 | Mirror features | – | features, plane, name?, keepOnFailure?, doc? | текст |
| [feature_pattern_circular](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L137) · 137 | Circular pattern | – | features, axis, count, totalAngleDeg?, equalSpacing?, name?, keepOnFailure?, doc? | текст |
| [feature_pattern_curve](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L158) · 158 | Curve-driven pattern | – | features, curve, count, spacingMm?, reverse?, align?, name?, keepOnFailure?, doc? | текст |
| [feature_pattern_fill](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L180) · 180 | Fill pattern | – | face, spacingMm, holeDiameterMm?, features?, layout?, marginMm?, directionRef?, staggerDeg?, name?, keepOnFailure?, doc? | текст |
| [feature_pattern_linear](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L113) · 113 | Linear pattern | – | features, count, spacingMm, direction?, directionRef?, direction2?, count2?, spacing2Mm?, name?, keepOnFailure?, doc? | текст |
| [feature_recognize](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L54) · 54 | Recognize features (FeatureWorks) | – | kinds?, constrainSketches?, doc? | текст |
| [feature_rename](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L66) · 66 | Rename feature | I | feature, newName, doc? | текст |
| [feature_revolve](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L22) · 22 | Revolve (boss or cut) | – | sketch?, axis?, angleDeg?, angle2Deg?, cut?, merge?, name?, keepOnFailure?, doc? | текст |
| [feature_rib](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L110) · 110 | Rib | – | thicknessMm, sketch?, bothSides?, flipMaterial?, normalToSketch?, draftDeg?, name?, keepOnFailure?, doc? | текст |
| [feature_rollback](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L76) · 76 | Move rollback bar | I | to, before?, doc? | текст |
| [feature_shell](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L68) · 68 | Shell | – | removeFaces, thicknessMm, outward?, name?, keepOnFailure?, doc? | текст |
| [feature_split_line](../../src/SolidWorksMcp.Server/Tools/FeatureTools.cs#L86) · 86 | Split line | – | faces, sketch?, direction?, name?, keepOnFailure?, doc? | текст |
| [feature_suppress_set](../../src/SolidWorksMcp.Server/Tools/FeatureManagementTools.cs#L42) · 42 | Suppress or unsuppress | I | features, suppressed, configs?, doc? | текст |
| [feature_sweep](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L24) · 24 | Sweep (boss or cut) | – | path, profile?, circularProfileDiameterMm?, guides?, cut?, twistDeg?, merge?, name?, keepOnFailure?, doc? | текст |
| [feature_thread](../../src/SolidWorksMcp.Server/Tools/FeatureTools.cs#L66) · 66 | Modelled thread | – | edge, size, depthMm, method?, leftHanded?, name?, keepOnFailure?, doc? | текст |
| [feature_thread_cosmetic](../../src/SolidWorksMcp.Server/Tools/AdvancedFeatureTools.cs#L132) · 132 | Cosmetic thread | – | edge, size?, diameterMm?, depthMm?, throughAll?, standard?, name?, keepOnFailure?, doc? | текст |
| [mold_split](../../src/SolidWorksMcp.Server/Tools/PartFeatureTools.cs#L249) · 249 | Mold core and cavity | – | pull?, shrinkagePct?, marginMm?, minDraftDeg?, keepOnFailure?, doc? | текст |

## inspect (15)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [body_list](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L19) · 19 | List bodies | RI | doc? | текст |
| [edge_list](../../src/SolidWorksMcp.Server/Tools/InspectTools.cs#L48) · 48 | List edges | RI | where?, limit?, offset?, withFaces?, doc? | текст |
| [face_list](../../src/SolidWorksMcp.Server/Tools/InspectTools.cs#L35) · 35 | List faces | RI | where?, limit?, offset?, doc? | текст |
| [feature_list](../../src/SolidWorksMcp.Server/Tools/InspectTools.cs#L23) · 23 | Feature tree | RI | includeSystem?, limit?, offset?, doc? | текст |
| [model_check](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L49) · 49 | Check geometry | RI | kind?, body?, pull?, minDeg?, limitMm?, doc? | текст |
| [model_compare](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L82) · 82 | Compare revisions | RI | other, doc? | текст |
| [model_cost](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L104) · 104 | Cost estimate | I | lotSize?, quantity?, doc? | текст |
| [model_cut_list](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L116) · 116 | Cut list | I | update?, doc? | текст |
| [model_info](../../src/SolidWorksMcp.Server/Tools/InspectTools.cs#L15) · 15 | Model summary | RI | doc? | текст |
| [model_mass](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L38) · 38 | Mass properties | RI | body?, doc? | текст |
| [model_measure](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L27) · 27 | Measure | RI | a, b?, doc? | текст |
| [model_review](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L72) · 72 | Design review | RI | doc? | текст |
| [model_section](../../src/SolidWorksMcp.Server/Tools/MeasureTools.cs#L93) · 93 | Section properties | RI | faces, doc? | текст |
| [vertex_list](../../src/SolidWorksMcp.Server/Tools/InspectTools.cs#L62) · 62 | List vertices | RI | where?, limit?, offset?, doc? | текст |
| [view_screenshot](../../src/SolidWorksMcp.Server/Tools/ViewTools.cs#L17) · 17 | Screenshot | RI | view?, zoomToFit?, displayMode?, hidePlanes?, hideSketches?, maxSizePx?, file?, overwrite?, section?, sectionOffsetMm?, sectionReverse?, doc? | MCP |

## properties (15)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [appearance_set](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L221) · 221 | Set color | I | colorRgb, transparency?, target?, doc? | текст |
| [config_activate](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L163) · 163 | Activate configuration | I | name, kind?, doc? | текст |
| [config_add](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L144) · 144 | Add configuration | – | name, activate?, kind?, doc? | текст |
| [config_delete](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L179) · 179 | Delete configuration | D | name, kind?, doc? | текст |
| [config_list](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L137) · 137 | List configurations | RI | doc? | текст |
| [config_table](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L191) · 191 | Configuration table | I | rows?, columns?, doc? | текст |
| [equation_delete](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L125) · 125 | Delete equation | D | lhs, doc? | текст |
| [equation_list](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L104) · 104 | List equations | RI | doc? | текст |
| [equation_set](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L112) · 112 | Set equation | I | lhs, expression, doc? | текст |
| [material_add](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L43) · 43 | Add a custom material | – | name, densityKgM3, elasticModulusGpa, poissonRatio, shearModulusGpa?, yieldMpa?, tensileMpa?, thermalConductivityWmK?, specificHeatJkgK?, thermalExpansionPerK?, classification?, database?, overwrite? | текст |
| [material_list](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L20) · 20 | List materials | RI | filter?, limit?, offset? | текст |
| [material_set](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L30) · 30 | Set material | I | name, database?, configuration?, doc? | текст |
| [prop_delete](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L93) · 93 | Delete custom property | D | name, configuration?, doc? | текст |
| [prop_list](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L72) · 72 | List custom properties | RI | configuration?, doc? | текст |
| [prop_set](../../src/SolidWorksMcp.Server/Tools/PropertiesTools.cs#L81) · 81 | Set custom property | I | name, value, configuration?, type?, doc? | текст |

## reference (5)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [ref_axis](../../src/SolidWorksMcp.Server/Tools/ReferenceTools.cs#L43) · 43 | Reference axis | – | kind, entities?, points?, name?, doc? | текст |
| [ref_coordsys](../../src/SolidWorksMcp.Server/Tools/ReferenceTools.cs#L91) · 91 | Coordinate system | – | origin, xAxis?, yAxis?, name?, doc? | текст |
| [ref_curve](../../src/SolidWorksMcp.Server/Tools/ReferenceTools.cs#L71) · 71 | Reference curve | – | kind, sketch?, faces?, ontoSketch?, entities?, points?, name?, doc? | текст |
| [ref_plane](../../src/SolidWorksMcp.Server/Tools/ReferenceTools.cs#L19) · 19 | Reference plane | – | kind, @base?, offsetMm?, angleDeg?, axis?, points?, point?, second?, flip?, name?, doc? | текст |
| [ref_point](../../src/SolidWorksMcp.Server/Tools/ReferenceTools.cs#L57) · 57 | Reference point | – | kind, at?, entities?, name?, doc? | текст |

## session (5)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [dialog_list](../../src/SolidWorksMcp.Server/Tools/SessionTools.cs#L32) · 32 | List SOLIDWORKS dialogs | RI | – | текст |
| [dialog_respond](../../src/SolidWorksMcp.Server/Tools/SessionTools.cs#L37) · 37 | Answer a SOLIDWORKS dialog | D | handle, button, confirm? | текст |
| [sw_connect](../../src/SolidWorksMcp.Server/Tools/SessionTools.cs#L23) · 23 | Connect to SOLIDWORKS | I | launch? | текст |
| [sw_help](../../src/SolidWorksMcp.Server/Tools/HelpTools.cs#L12) · 12 | Help and guides | RI | topic? | текст |
| [sw_status](../../src/SolidWorksMcp.Server/Tools/SessionTools.cs#L15) · 15 | SOLIDWORKS status | RI | – | текст |

## sheetmetal (7)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [sheetmetal_base_flange](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L20) · 20 | Sheet-metal base flange | – | thicknessMm, bendRadiusMm, kFactor?, reverse?, sketch?, keepOnFailure?, doc? | текст |
| [sheetmetal_bend](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L104) · 104 | Sheet-metal sketched bend | – | fromMm, toMm, fixedAtMm?, angleDeg?, radiusMm?, position?, flip?, keepOnFailure?, doc? | текст |
| [sheetmetal_edge_flange](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L40) · 40 | Sheet-metal edge flange | – | edges, lengthMm, angleDeg?, position?, bendRadiusMm?, keepOnFailure?, doc? | текст |
| [sheetmetal_export_flat](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L136) · 136 | Export flat pattern | D | path, bendLines?, overwrite?, doc? | текст |
| [sheetmetal_flatten](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L126) · 126 | Flatten / fold sheet metal | I | flat, doc? | текст |
| [sheetmetal_hem](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L81) · 81 | Sheet-metal hem | – | edges, type?, lengthMm?, gapMm?, radiusMm?, angleDeg?, position?, reverse?, keepOnFailure?, doc? | текст |
| [sheetmetal_miter_flange](../../src/SolidWorksMcp.Server/Tools/SheetMetalTools.cs#L60) · 60 | Sheet-metal miter flange | – | edges, lengthMm, angleDeg?, position?, bendRadiusMm?, gapMm?, keepOnFailure?, doc? | текст |

## simulation (5)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [sim_delete](../../src/SolidWorksMcp.Server/Tools/SimulationTools.cs#L118) · 118 | Delete simulation studies | D | studies?, doc? | текст |
| [sim_list](../../src/SolidWorksMcp.Server/Tools/SimulationTools.cs#L109) · 109 | List simulation studies | RI | doc? | текст |
| [sim_plot](../../src/SolidWorksMcp.Server/Tools/SimulationTools.cs#L83) · 83 | Simulation result plot (image) | – | study?, result?, mode?, deformed?, view?, maxSizePx?, file?, overwrite?, doc? | MCP |
| [sim_run](../../src/SolidWorksMcp.Server/Tools/SimulationTools.cs#L53) · 53 | Frequency, buckling or thermal analysis (FEA) | – | type, fixedFaces?, fixtures?, loads?, modes?, thermal?, material?, meshSizeMm?, keepStudy?, studyName?, doc? | текст |
| [sim_static](../../src/SolidWorksMcp.Server/Tools/SimulationTools.cs#L19) · 19 | Static stress analysis (FEA) | – | loads, fixedFaces?, fixtures?, material?, meshSizeMm?, keepStudy?, studyName?, contacts?, convergence?, nonlinear?, reportPath?, doc? | текст |

## sketch (18)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [sketch_add](../../src/SolidWorksMcp.Server/Tools/SketchTools.cs#L27) · 27 | Add sketch entities | – | entities, doc? | текст |
| [sketch_chamfer](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L108) · 108 | Sketch chamfer | – | distanceMm, type?, distance2Mm?, angleDeg?, segments?, at?, doc? | текст |
| [sketch_construction_set](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L166) · 166 | Set construction geometry | I | segments, construction, doc? | текст |
| [sketch_convert](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L157) · 157 | Convert entities | – | entities, doc? | текст |
| [sketch_delete](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L176) · 176 | Delete sketch segments | D | segments, doc? | текст |
| [sketch_dimension_add](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L38) · 38 | Add sketch dimension | – | entities, kind, valueMm?, valueDeg?, textAt?, doc? | текст |
| [sketch_edit](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L19) · 19 | Edit sketch | I | sketch, doc? | текст |
| [sketch_extend](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L75) · 75 | Extend sketch segment | – | segment, end?, doc? | текст |
| [sketch_fillet](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L97) · 97 | Sketch fillet | – | radiusMm, segments?, at?, doc? | текст |
| [sketch_finish](../../src/SolidWorksMcp.Server/Tools/SketchTools.cs#L54) · 54 | Finish sketch | – | doc? | текст |
| [sketch_import](../../src/SolidWorksMcp.Server/Tools/SketchTools.cs#L40) · 40 | Import DXF/DWG | – | path, on?, units?, doc? | текст |
| [sketch_info](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L28) · 28 | Sketch info | RI | sketch?, doc? | текст |
| [sketch_mirror](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L147) · 147 | Sketch mirror | – | entities, about, doc? | текст |
| [sketch_offset](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L84) · 84 | Offset sketch segments | – | segments, distanceMm, side?, chain?, doc? | текст |
| [sketch_pattern](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L123) · 123 | Sketch pattern | – | kind, entities, countX?, spacingXMm?, countY?, spacingYMm?, angleDeg?, center?, count?, totalAngleDeg?, doc? | текст |
| [sketch_relation_add](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L52) · 52 | Add sketch relation | – | relation, entities, doc? | текст |
| [sketch_start](../../src/SolidWorksMcp.Server/Tools/SketchTools.cs#L16) · 16 | Start sketch | – | on?, threeD?, doc? | текст |
| [sketch_trim](../../src/SolidWorksMcp.Server/Tools/SketchEditTools.cs#L66) · 66 | Trim sketch segment | D | at, doc? | текст |

## weldments (2)

| Метод · строка | Title | Флаги | Аргументы | Ответ |
|---|---|---|---|---|
| [weldment_finish](../../src/SolidWorksMcp.Server/Tools/WeldmentTools.cs#L41) · 41 | Weldment trim, end cap, gusset, weld bead | – | kind, bodies?, boundary?, corner?, gapMm?, coped?, faces?, faces2?, thicknessMm?, offsetMm?, direction?, insetMm?, legsMm?, location?, side?, sizeMm?, tangent?, lengthMm?, pitchMm?, keepOnFailure?, doc? | текст |
| [weldment_member](../../src/SolidWorksMcp.Server/Tools/WeldmentTools.cs#L19) · 19 | Weldment structural member | – | type, size, standard?, sketch?, segments?, corner?, rotateDeg?, keepOnFailure?, doc? | текст |
