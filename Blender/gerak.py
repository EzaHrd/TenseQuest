"""Memilih gerakan dari Universal Animation Library 1 dan 2 (Quaternius, CC0) menjadi satu FBX tanpa mesh.

Pakai: blender -b -P gerak.py -- <UAL1.glb> <UAL2.glb> <keluaran.fbx>
"""
import sys
import bpy

PILIH = """A_TPose Idle_Loop Walk_Loop Walk_Formal_Loop Jog_Fwd_Loop Sprint_Loop Jump_Start Jump_Loop Jump_Land Roll Spell_Simple_Enter Spell_Simple_Idle_Loop Spell_Simple_Shoot
Dance_Loop Hit_Chest Hit_Head Death01 Idle_Talking_Loop Interact Fixing_Kneeling Push_Loop Idle_Torch_Loop Sitting_Idle_Loop Hit_Knockback LayToIdle OverhandThrow Idle_FoldArms_Loop
Idle_No_Loop Yes Farm_Harvest Farm_Watering TreeChopping_Loop Walk_Carry_Loop Idle_Lantern_Loop Idle_Rail_Call Consume
Sword_Idle Sword_Regular_A Sword_Regular_B Sword_Regular_C Punch_Cross Melee_Hook""".split()

a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
rangka = None
for i, p in enumerate(a[:2]):
    sebelum = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=p)
    baru = [o for o in bpy.data.objects if o not in sebelum]
    arm = next(o for o in baru if o.type == 'ARMATURE')
    for o in baru:
        if o.type == 'MESH' or (i and o is arm):
            pass
    if i == 0:
        rangka = arm
    if arm.animation_data:
        for t in list(arm.animation_data.nla_tracks):
            arm.animation_data.nla_tracks.remove(t)
        arm.animation_data.action = None
    for o in baru:
        if o is not rangka:
            bpy.data.objects.remove(o)
for act in list(bpy.data.actions):
    n = act.name.split('.')[0]
    if n not in PILIH or '.' in act.name:
        bpy.data.actions.remove(act)
print('GERAK', len(bpy.data.actions), sorted(set(PILIH) - {x.name for x in bpy.data.actions}))
rangka.name = 'Rangka'
rangka.animation_data_create()
bpy.ops.object.select_all(action='DESELECT')
rangka.select_set(True)
bpy.context.view_layer.objects.active = rangka
bpy.context.scene.render.fps = 30
bpy.ops.export_scene.fbx(filepath=a[2], use_selection=True, object_types={'ARMATURE'}, apply_scale_options='FBX_SCALE_ALL', axis_forward='Z', axis_up='Y', add_leaf_bones=False,
                         bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_use_all_bones=True, bake_anim_simplify_factor=0.4, bake_anim_step=1.0)
