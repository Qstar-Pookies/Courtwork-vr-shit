// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private enum BurnoutFX.Phase // TypeDefIndex: 2687
{
	// Fields
	public int value__; // 0x0
	public const BurnoutFX.Phase Idle = 0;
	public const BurnoutFX.Phase Run = 1;
	public const BurnoutFX.Phase Fading = 2;
	public const BurnoutFX.Phase Done = 3;
}

// Namespace: 
private struct BurnoutFX.Pose // TypeDefIndex: 2688
{
	// Fields
	public Vector3 pos; // 0x0
	public float yaw; // 0xC
	public float tiltPitch; // 0x10
	public float tiltRoll; // 0x14
	public float gPitch; // 0x18
	public float gRoll; // 0x1C
	public float hop; // 0x20
	public float squash; // 0x24
	public float steer; // 0x28
	public float slide; // 0x2C
	public float speed; // 0x30
	public float scale; // 0x34
	public float rearSpin; // 0x38
	public float frontSpin; // 0x3C
	public float wobble; // 0x40
	public bool visible; // 0x44
	public bool grounded; // 0x45
	public bool skidding; // 0x46
	public Vector3 heading; // 0x48
}

// Namespace: Courtwork.FX
[DisallowMultipleComponent]
[ExecuteAlways]
public sealed class BurnoutFX : MonoBehaviour, IHoopFX, ICourtFX // TypeDefIndex: 2689
{
	// Fields
	private static readonly Vector3[] WheelCorners; // 0x0
	private const float HotTime = 0.8;
	private const float MarkStep = 0.16;
	private static readonly float[] MarkWidth; // 0x8
	private static readonly float[] MarkAlpha; // 0x10
	private Mesh skidMesh; // 0x20
	private readonly List<Vector3> sVerts; // 0x28
	private readonly List<Color> sCols; // 0x30
	private readonly List<Vector2> sUv; // 0x38
	private readonly List<Vector2> sHeat; // 0x40
	private readonly List<float> sBirth; // 0x48
	private readonly List<int> sTris; // 0x50
	private readonly Vector3[] lastPos; // 0x58
	private readonly Vector3[] lastDir; // 0x60
	private readonly int[] lastPair; // 0x68
	private readonly float[] lastV; // 0x70
	private int hotFrom; // 0x78
	private bool skidDirty; // 0x7C
	private bool flashPortalFired; // 0x7D
	[Header("Behaviour")]
	[Tooltip("Destroy the GameObject once everything has faded (Play mode only).")]
	[SerializeField]
	private bool destroyWhenDone; // 0x7E
	[Header("Placement")]
	[Tooltip("Rim height above the floor in metres, used when no floor collider is found.")]
	[SerializeField]
	[Min(0.5)]
	private float rimHeight; // 0x80
	[Tooltip("Distance from the rim to the donut circle centre (m).")]
	[SerializeField]
	[Min(2)]
	private float circleDistance; // 0x84
	[Tooltip("Donut circle radius, the path of the car's centre (m).")]
	[SerializeField]
	[Min(1)]
	private float circleRadius; // 0x88
	[Tooltip("How high the portal opens above the floor (m, shortened under a low ceiling).")]
	[SerializeField]
	[Min(3)]
	private float dropHeight; // 0x8C
	[Header("Rig (wired by Courtwork > FX > Rebuild Burnout FX Assets)")]
	[SerializeField]
	private Transform arena; // 0x90
	[SerializeField]
	private Transform carRoot; // 0x98
	[SerializeField]
	private Transform carBody; // 0xA0
	[SerializeField]
	private Transform[] steerPivots; // 0xA8
	[SerializeField]
	private Transform[] wheels; // 0xB0
	[SerializeField]
	private Renderer[] carRenderers; // 0xB8
	[Header("Sprites and decals")]
	[SerializeField]
	private Renderer portalRing; // 0xC0
	[SerializeField]
	private Renderer portalHalo; // 0xC8
	[SerializeField]
	private Renderer[] beams; // 0xD0
	[SerializeField]
	private Renderer exitRing; // 0xD8
	[SerializeField]
	private Renderer exitHalo; // 0xE0
	[SerializeField]
	private Renderer shock; // 0xE8
	[SerializeField]
	private Renderer shock2; // 0xF0
	[SerializeField]
	private Renderer scorch; // 0xF8
	[SerializeField]
	private Renderer floorFlare; // 0x100
	[SerializeField]
	private Renderer underglow; // 0x108
	[SerializeField]
	private Renderer skidRenderer; // 0x110
	[SerializeField]
	private MeshFilter skidFilter; // 0x118
	[Header("Particles")]
	[SerializeField]
	private ParticleSystem[] allSystems; // 0x120
	[SerializeField]
	private ParticleSystem flashPortal; // 0x128
	[SerializeField]
	private ParticleSystem flashImpact; // 0x130
	[SerializeField]
	private ParticleSystem flashExit; // 0x138
	[SerializeField]
	private ParticleSystem portalSparks; // 0x140
	[SerializeField]
	private ParticleSystem impactSparks; // 0x148
	[SerializeField]
	private ParticleSystem dust; // 0x150
	[SerializeField]
	private ParticleSystem launchSmoke; // 0x158
	[SerializeField]
	private ParticleSystem exitSparks; // 0x160
	[SerializeField]
	private ParticleSystem smokeL; // 0x168
	[SerializeField]
	private ParticleSystem smokeR; // 0x170
	[SerializeField]
	private ParticleSystem smokeBank; // 0x178
	[SerializeField]
	private ParticleSystem sparkL; // 0x180
	[SerializeField]
	private ParticleSystem sparkR; // 0x188
	[SerializeField]
	private ParticleSystem rubberL; // 0x190
	[SerializeField]
	private ParticleSystem rubberR; // 0x198
	[SerializeField]
	private ParticleSystem tailTrailL; // 0x1A0
	[SerializeField]
	private ParticleSystem tailTrailR; // 0x1A8
	[SerializeField]
	private ParticleSystem streaks; // 0x1B0
	[SerializeField]
	private ParticleSystem flameL; // 0x1B8
	[SerializeField]
	private ParticleSystem flameR; // 0x1C0
	[SerializeField]
	private ParticleSystem[] pins; // 0x1C8
	[SerializeField]
	private int[] pinKinds; // 0x1D0
	private const float TAppear = 0.3;
	private const float TImpact = 0.95;
	private const float TRev = 1.2;
	private const float TDonutStart = 1.45;
	private const float DonutTime = 3.3;
	private const float ExitDuration = 0.95;
	private const float ExitMinImpactGap = 0.95;
	private const float FadeTime = 1.75;
	private const float MaxFadeTime = 2.4;
	private const float LapsTotal = 3.25;
	private const float Tau = 0.45;
	private const float SlideMax = 52;
	private const float PeelTime = 0.2;
	private const float ClimbRamp = 0.4;
	private const float ClimbDeg = 78;
	private const float WheelRadiusFront = 0.38;
	private const float WheelRadiusRear = 0.4;
	private static readonly int FadeId; // 0x18
	private static readonly int FlashId; // 0x1C
	private static readonly int RedGlowId; // 0x20
	private static readonly int RimAmountId; // 0x24
	private readonly List<ParticleSystem> running; // 0x1D8
	private ParticleSystem.Particle[] particleBuffer; // 0x1E0
	private MaterialPropertyBlock block; // 0x1E8
	private BurnoutFX.Phase phase; // 0x1F0
	private bool manualSimulation; // 0x1F4
	private float age; // 0x1F8
	private float fadeClock; // 0x1FC
	private float radius; // 0x200
	private float height; // 0x204
	private float theta0; // 0x208
	private float thetaEnd; // 0x20C
	private float omegaMax; // 0x210
	private float exitAt; // 0x214
	private bool collapsed; // 0x218
	private bool hasFloor; // 0x219
	private float floorY; // 0x21C
	private Vector3 prevCarPos; // 0x220
	private bool hasPrev; // 0x22C
	private bool evAppear; // 0x22D
	private bool evImpact; // 0x22E
	private bool evBounce2; // 0x22F
	private bool evBackfire1; // 0x230
	private bool evBackfire2; // 0x231
	private bool evExit; // 0x232
	private bool evGone; // 0x233
	private float spinRear; // 0x234
	private float spinFront; // 0x238
	private Vector3 landPos; // 0x23C
	private Vector3 exitEndPos; // 0x248
	private Vector3 exitDir; // 0x254
	private float exitClimb; // 0x260
	private static readonly Collider[] overlapBuffer; // 0x28

	// Properties
	private float Gone { get; }
	public bool IsPlaying { get; }
	public bool IsFinished { get; }
	public float Age { get; }
	public bool Ending { get; }

	// Methods

	private void Eval(float t, out BurnoutFX.Pose p)
	{
		bool bVar1;
		bool bVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		ulong uVar8;
		Il2CppClass *pIVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		undefined8 uVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		float fStack_94;
		float fStack_48;
		float fStack_44;

		(p.heading).z = 0.0;
		p.gPitch = 0.0;
		p.gRoll = 0.0;
		p.tiltPitch = 0.0;
		p.tiltRoll = 0.0;
		p.steer = 0.0;
		p.slide = 0.0;
		p.hop = 0.0;
		p.squash = 0.0;
		p.rearSpin = 0.0;
		p.frontSpin = 0.0;
		p.speed = 0.0;
		p.scale = 0.0;
		(p.heading).x = 0.0;
		(p.heading).y = 0.0;
		p.wobble = 0.0;
		p.visible = false;
		p.grounded = false;
		p.skidding = false;
		p.field_0x47 = 0;
		p.scale = 1.0;
		*(undefined8 *)&(p.pos).z = 0;
		(p.pos).x = 0.0;
		(p.pos).y = 0.0;
		p.visible = true;
		fVar11 = t;
		if (this.exitAt <= t) {
			fVar11 = this.exitAt;
		}
		fVar13 = 0.0;
		if (0.0 <= fVar11 + -1.45) {
			fVar13 = fVar11 + -1.45;
		}
		fVar4 = (float)func_0x05c33a20(fVar13 / -0.45);
		fVar22 = this.omegaMax;
		fVar5 = this.theta0 + fVar22 * (fVar13 + (1.0 - fVar4) * -0.45);
		if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar10 = 1.0;
		if (fVar13 / 0.75 <= 1.0) {
			fVar10 = fVar13 / 0.75;
		}
		fVar6 = (float)func_0x05c33a30(fVar13 * 2.7);
		fVar18 = 1.0;
		if (fVar13 / 1.2 <= 1.0) {
			fVar18 = fVar13 / 1.2;
		}
		fVar18 = fVar10 * fVar10 * (3.0 - (fVar10 + fVar10)) * 52.0 + fVar6 * 5.0 * fVar18 * fVar18 * (3.0 - (fVar18 + fVar18));
		func_0x05c33a10(fVar5,&fStack_44,&fStack_48);
		fVar10 = this.radius;
		(p.heading).y = 0.0;
		fVar23 = fVar22 * (1.0 - fVar4) * fVar10;
		(p.heading).z = fStack_48;
		fVar6 = fStack_44 * fVar10;
		fVar5 = fVar5 * -57.29578;
		p.slide = fVar18;
		p.speed = fVar23;
		fVar17 = fStack_48 * fVar10;
		fVar10 = fVar10 * 0.0;
		(p.heading).x = -fStack_44;
		fVar22 = fVar18 * 0.6;
		(p.pos).x = fVar17;
		(p.pos).y = fVar10;
		(p.pos).z = fVar6;
		p.yaw = fVar5 - fVar18;
		fVar4 = 0.0;
		if ((0.0 <= fVar22) && (fVar4 = fVar22, 32.0 < fVar22)) {
			fVar4 = 32.0;
		}
		p.steer = fVar4;
		fVar22 = (t + -1.2) * 4.0;
		fVar4 = 0.0;
		if ((0.0 <= fVar22) && (fVar4 = fVar22, 1.0 < fVar22)) {
			fVar4 = 1.0;
		}
		uVar16 = NEON_fmov(0x40400000,4);
		fVar22 = 1.0;
		if (fVar13 / 0.3 <= 1.0) {
			fVar22 = fVar13 / 0.3;
		}
		fVar4 = fVar4 * fVar4 * ((float)((ulong)uVar16 >> 0x20) - (fVar4 + fVar4));
		p.wobble = (1.0 - fVar22 * fVar22 * ((float)uVar16 - (fVar22 + fVar22))) * fVar4;
		if (0.95 <= fVar11) {
			fVar22 = 0.0;
			fVar11 = 0.0;
			fVar14 = t + -0.95;
			fVar24 = (fVar14 + -0.07) / 0.46;
			fVar7 = fVar14 + -0.53;
			fVar19 = fVar14 + -0.79;
			fVar20 = fVar7 / 0.26;
			bVar2 = true;
			if ((fVar24 <= 1.0) && (bVar2 = false, !NAN(fVar24))) {
				bVar2 = fVar24 < 0.0;
			}
			fVar12 = (1.0 - fVar24) * fVar24 * 1.68;
			fVar24 = fVar19 / 0.14;
			if (bVar2) {
				fVar12 = 0.0;
			}
			bVar2 = true;
			if ((fVar20 <= 1.0) && (bVar2 = false, !NAN(fVar20))) {
				bVar2 = fVar20 < 0.0;
			}
			fVar20 = (1.0 - fVar20) * fVar20 * 0.4;
			if (bVar2) {
				fVar20 = 0.0;
			}
			bVar2 = true;
			if ((fVar24 <= 1.0) && (bVar2 = false, !NAN(fVar24))) {
				bVar2 = fVar24 < 0.0;
			}
			fVar24 = (1.0 - fVar24) * fVar24 * 0.1;
			if (bVar2) {
				fVar24 = 0.0;
			}
			fVar24 = fVar24 + fVar12 + fVar20;
			p.hop = fVar24;
			if (0.0 <= fVar14) {
				fVar20 = (float)func_0x05c33a20(fVar14 * -10.0);
				fVar11 = (float)func_0x05c33a80(fVar14 * 32.0);
				fVar11 = fVar11 * fVar20 * 0.1;
			}
			if (0.0 <= fVar7) {
				fVar20 = (float)func_0x05c33a20(fVar7 * -10.0);
				fVar22 = (float)func_0x05c33a80(fVar7 * 32.0);
				fVar22 = fVar22 * fVar20 * 0.05;
			}
			fVar20 = 0.0;
			if (0.0 <= fVar19) {
				fVar7 = (float)func_0x05c33a20(fVar19 * -10.0);
				fVar20 = (float)func_0x05c33a80(fVar19 * 32.0);
				fVar20 = fVar20 * fVar7 * 0.025;
			}
			p.squash = fVar11 + fVar22 + fVar20;
			fVar22 = (float)func_0x05c33a20(fVar14 * -9.0);
			fVar20 = (float)func_0x05c33a80(fVar14 * 15.0);
			fVar14 = fVar13 + fVar13;
			fVar11 = 0.0;
			if ((0.0 <= fVar14) && (fVar11 = fVar14, 1.0 < fVar14)) {
				fVar11 = 1.0;
			}
			fVar14 = 1.0;
			if (fVar13 / 0.7 <= 1.0) {
				fVar14 = fVar13 / 0.7;
			}
			bVar2 = fVar24 < 0.02;
			p.gPitch = fVar20 * fVar22 * 5.0 + fVar11 * fVar11 * (3.0 - (fVar11 + fVar11)) * -1.2;
			p.gRoll = fVar14 * fVar14 * (3.0 - (fVar14 + fVar14)) * 6.0;
			p.grounded = bVar2;
		}
		else {
			fVar22 = (fVar11 + -0.3) / 0.65;
			fVar13 = 0.0;
			if ((0.0 <= fVar22) && (fVar13 = fVar22, 1.0 < fVar22)) {
				fVar13 = 1.0;
			}
			uVar16 = NEON_fmov(0x3f800000,4);
			fVar22 = (1.0 - fVar13 * fVar13) * this.height;
			fVar24 = (float)((ulong)uVar16 >> 0x20) - fVar13;
			uVar16 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			*(ulong *)&(p.pos).z = CONCAT44(fVar5 + fVar24 * fVar24 * 190.0, fVar6 + fVar22 * *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2]. interfaceType);
			(p.pos).x = fVar17 + fVar22 * (float)uVar16;
			(p.pos).y = fVar10 + fVar22 * (float)((ulong)uVar16 >> 0x20);
			fVar22 = (float)func_0x05c33a30(fVar13 * 8.0);
			bVar2 = false;
			p.grounded = false;
			p.visible = 0.3 <= fVar11;
			p.tiltPitch = fVar24 * 38.0 * (1.0 - fVar13 * 0.3);
			p.tiltRoll = fVar24 * 16.0 * fVar22;
		}
		fVar11 = fVar23 / 0.4;
		if (fVar23 / 0.4 <= fVar4 * 48.0) {
			fVar11 = fVar4 * 48.0;
		}
		uVar8 = CONCAT44(fVar23 / 0.38,fVar11);
		bVar1 = false;
		if (1.45 <= t) {
			bVar1 = bVar2;
		}
		uVar8 = uVar8 ^ (uVar8 ^ 0x4278000042780000) & CONCAT44(-(uint)(62.0 < fVar23 / 0.38),-(uint)(62.0 < fVar11));
		bVar2 = false;
		if (0.5 < fVar4) {
			bVar2 = bVar1;
		}
		p.skidding = bVar2;
		p.rearSpin = (float)(int)uVar8;
		p.frontSpin = (float)(int)(uVar8 >> 0x20);
		fVar11 = t - this.exitAt;
		if (0.0 < fVar11) {
			fVar4 = 0.0;
			fVar22 = (float)NEON_fminnm(fVar11,0x3f733333);
			fVar13 = 0.0;
			if (0.0 < fVar22) {
				fVar24 = this.exitClimb;
				fVar4 = 0.0;
				fVar20 = 0.0;
				fVar13 = 0.0;
				do {
					fVar14 = 0.01;
					if (fVar22 - fVar20 <= 0.01) {
						fVar14 = fVar22 - fVar20;
					}
					fVar7 = fVar20 + fVar14 * 0.5;
					fVar12 = fVar7 + -0.2;
					fVar15 = fVar12 / 0.4;
					fVar19 = 0.0;
					if (0.0 <= fVar12) {
						fVar19 = fVar12;
					}
					fVar12 = 0.0;
					if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
						fVar12 = 1.0;
					}
					fVar7 = (float)NEON_fminnm(fVar7,0x3e4ccccd);
					fVar19 = fVar23 + fVar7 * 14.0 + fVar19 * 10.0;
					func_0x05c33a10(fVar12 * fVar12 * (3.0 - (fVar12 + fVar12)) * 78.0 * 0.017453292,&fStack_94, &fStack_98);
					fVar20 = fVar20 + 0.01;
					fVar4 = fVar4 + fVar14 * fVar19 * fStack_98;
					fVar13 = fVar13 + fVar24 * fVar14 * fVar19 * fStack_94;
				} while (fVar20 < fVar22);
			}
			fVar20 = fVar22 + -0.2;
			fVar14 = fVar20 / 0.4;
			fVar24 = 0.0;
			if ((0.0 <= fVar14) && (fVar24 = fVar14, 1.0 < fVar14)) {
				fVar24 = 1.0;
			}
			fVar19 = fVar11 / 0.3;
			fVar14 = fVar24 * fVar24 * (3.0 - (fVar24 + fVar24)) * 78.0;
			fVar24 = 0.0;
			if ((0.0 <= fVar19) && (fVar24 = fVar19, 1.0 < fVar19)) {
				fVar24 = 1.0;
			}
			fVar7 = 0.0;
			if (0.0 <= fVar20) {
				fVar7 = fVar20;
			}
			fVar21 = (float)NEON_fminnm(fVar22,0x3e4ccccd);
			func_0x05c33a10(fVar14 * 0.017453292,&fStack_9c,&fStack_a0);
			uVar16 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar22 = (float)uVar16 * fStack_9c;
			fVar15 = fVar22 - fStack_44 * fStack_a0;
			fVar20 = (float)((ulong)uVar16 >> 0x20) * fStack_9c + fStack_a0 * 0.0;
			fVar12 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			fVar22 = fStack_48 * fStack_a0 + fStack_9c * fVar12;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar18 = fVar18 * (1.0 - fVar24 * fVar24 * (3.0 - (fVar24 + fVar24)));
			fVar24 = SQRT(fVar15 * fVar15 + fVar20 * fVar20 + fVar22 * fVar22);
			if (fVar24 <= 1e-05) {
				pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				pIVar9 = pIVar3.interfaceType;
				fVar22 = (float)pIVar3.offset;
			}
			else {
				fVar22 = fVar22 / fVar24;
				pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				pIVar9 = CONCAT44(fVar20 / fVar24,fVar15 / fVar24);
			}
			fVar23 = fVar23 + fVar21 * 14.0 + fVar7 * 10.0;
			fVar20 = *(float *)&pIVar3[2].interfaceType;
			uVar16 = *(undefined8 *)&pIVar3[1].offset;
			p.slide = fVar18;
			fVar24 = fVar18 * 0.6;
			(p.pos).z = fVar6 + fStack_48 * fVar4 + fVar13 * fVar20;
			p.yaw = fVar5 - fVar18;
			(p.pos).x = (fVar17 - fStack_44 * fVar4) + (float)uVar16 * fVar13;
			(p.pos).y = fVar10 + fVar4 * 0.0 + (float)((ulong)uVar16 >> 0x20) * fVar13;
			fVar13 = 0.0;
			if ((0.0 <= fVar24) && (fVar13 = fVar24, 32.0 < fVar24)) {
				fVar13 = 32.0;
			}
			p.steer = fVar13;
			p.speed = fVar23;
			fVar4 = fVar11 / 0.15;
			p.tiltRoll = 0.0;
			p.tiltPitch = fVar14 * -1.08;
			fVar13 = 0.0;
			if ((0.0 <= fVar4) && (fVar13 = fVar4, 1.0 < fVar4)) {
				fVar13 = 1.0;
			}
			fVar5 = (fVar11 + -0.2) / 0.2;
			fVar4 = 0.0;
			if ((0.0 <= fVar5) && (fVar4 = fVar5, 1.0 < fVar5)) {
				fVar4 = 1.0;
			}
			p.gPitch = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13)) * -3.0 * (1.0 - fVar4 * fVar4 * (3.0 - (fVar4 + fVar4)));
			fVar13 = 0.0;
			if ((0.0 <= fVar19) && (fVar13 = fVar19, 1.0 < fVar19)) {
				fVar13 = 1.0;
			}
			p.hop = 0.0;
			p.squash = 0.0;
			*(Il2CppClass **)&p.heading = pIVar9;
			(p.heading).z = fVar22;
			p.grounded = fVar11 < 0.2;
			p.skidding = fVar11 < 0.2;
			fVar4 = (fVar11 + -0.81) / 0.14;
			p.gRoll = (1.0 - fVar13 * fVar13 * (3.0 - (fVar13 + fVar13))) * 6.0;
			fVar13 = 0.0;
			if ((0.0 <= fVar4) && (fVar13 = fVar4, 1.0 < fVar4)) {
				fVar13 = 1.0;
			}
			fVar4 = fVar23 / 0.4;
			if (fVar4 <= 52.0) {
				fVar4 = 52.0;
			}
			uVar8 = CONCAT44(fVar23 / 0.38,fVar4);
			p.scale = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13)) * -0.8 + 1.0;
			uVar8 = uVar8 ^ (uVar8 ^ 0x4278000042780000) & CONCAT44(-(uint)(62.0 < fVar23 / 0.38),-(uint)(62.0 < fVar4));
			p.visible = fVar11 < 0.95;
			p.rearSpin = (float)(int)uVar8;
			p.frontSpin = (float)(int)(uVar8 >> 0x20);
		}
		return;
	}

	private static float Hop(float tau, float start, float dur, float h)
	{
		bool bVar1;
		float fVar2;

		fVar2 = (tau - start) / dur;
		bVar1 = true;
		if ((fVar2 <= 1.0) && (bVar1 = false, !NAN(fVar2))) {
			bVar1 = fVar2 < 0.0;
		}
		fVar2 = (1.0 - fVar2) * fVar2 * h * 4.0;
		if (bVar1) {
			fVar2 = 0.0;
		}
		return fVar2;
	}

	private static float Kick(float tau, float land, float amp)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar2 = 0.0;
		fVar3 = tau - land;
		if (0.0 <= fVar3) {
			fVar1 = (float)func_0x05c33a20(fVar3 * -10.0);
			fVar2 = (float)func_0x05c33a80(fVar3 * 32.0);
			fVar2 = fVar2 * fVar1 * amp;
		}
		return fVar2;
	}

	private void ApplyPose(BurnoutFX.Pose p, float dt)
	{
		float *pfVar1;
		uint uVar2;
		undefined1 auVar3 [12];
		bool bVar4;
		Il2CppClass *pIVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		UnityEngine_Transform_array *pUVar7;
		ulong uVar8;
		UnityEngine_Object_o *exists;
		UnityEngine_Transform_o *pUVar9;
		UnityEngine_Renderer_array *pUVar10;
		long lVar11;
		ulong uVar12;
		float fVar14;
		float fVar15;
		float fVar16;
		undefined4 uVar17;
		float fVar19;
		float fVar20;
		undefined8 uVar21;
		float fVar22;
		undefined4 uVar23;
		float fVar25;
		undefined4 uVar26;
		float fVar27;
		undefined4 uVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		UnityEngine_Vector3_o UVar32;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Quaternion_o UVar33;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o point;
		UnityEngine_Vector3_o UStack_8c;
		float fVar13;
		float fVar18;
		float fVar24;

		pUVar9 = this.carRoot;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Implicit(pUVar9);
		if (!bVar4) {
			return;
		}
		UStack_8c.x = 0.0;
		UStack_8c.z = 0.0;
		UStack_8c.y = p.yaw * 0.017453292;
		UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
		fVar24 = UVar33.w;
		fVar18 = UVar33.z;
		fVar13 = UVar33.y;
		fVar30 = UVar33.x;
		UStack_8c.x = p.tiltPitch * 0.017453292;
		UStack_8c._4_8_ = (ulong)(uint)(p.tiltRoll * 0.017453292) << 0x20;
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
		fVar25 = rotation.w;
		fVar19 = rotation.z;
		fVar14 = rotation.y;
		fVar31 = rotation.x;
		fVar15 = p.hop;
		uVar26 = (p.pos).x;
		uVar28 = (p.pos).y;
		lVar11 = 0;
		uVar12 = 0;
		bVar4 = false;
		uVar21 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
		fVar29 = 1e+09;
		fVar16 = (p.pos).z;
		uVar8 = (ulong)(uint)fVar16;
		fVar20 = (float)uVar26 + (float)uVar21 * fVar15;
		fVar22 = (float)uVar28 + (float)((ulong)uVar21 >> 0x20) * fVar15;
		uVar21 = CONCAT44(fVar22,fVar20);
		fVar16 = fVar16 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * fVar15;
		fVar15 = fVar16;
		do {
			if (!bVar4) {
				if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088(fVar15,uVar8,uVar21);
				}
				bVar4 = true;
			}
			pIVar5 = Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar5 == null) goto LAB_029bcae8;
			if (*(uint *)&pIVar5.namespaze <= uVar12) goto LAB_029bcb78;
			UVar32.x = *(undefined4 *)((long)&(pIVar5.byval_arg).data + lVar11);
			UVar32.z = *(float *)((long)&(pIVar5.byval_arg).bits + lVar11);
			UVar32.y = *(float *)((long)&(pIVar5.byval_arg).data + lVar11 + 4) + -0.5;
			uVar23 = 0;
			uVar17 = 0;
			UVar32 = UnityEngine_Quaternion.op_Multiply(rotation,UVar32);
			uVar21 = CONCAT44(uVar23,UVar32.z);
			uVar8 = CONCAT44(uVar17,UVar32.y);
			fVar15 = UVar32.y + 0.5;
			uVar12 = uVar12 + 1;
			lVar11 = lVar11 + 0xc;
			if (fVar15 <= fVar29) {
				fVar29 = fVar15;
			}
		} while (uVar12 != 4);
		pUVar9 = this.carRoot;
		uVar21 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
		fVar15 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
		UVar32 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)ZEXT812(0x3f00000000000000));
		point.y = 0.5 - UVar32.y;
		point.x = 0.0 - UVar32.x;
		point.z = 0.0 - UVar32.z;
		UVar32 = UnityEngine_Quaternion.op_Multiply(UVar33,point);
		if (pUVar9 != null) {
			fVar27 = 0.0;
			if (fVar22 + fVar29 <= -0.0) {
				fVar27 = -(fVar22 + fVar29);
			}
			value.x = fVar20 + (float)uVar21 * fVar27 + UVar32.x;
			value.z = fVar16 + fVar27 * fVar15 + UVar32.z;
			value.y = fVar22 + (float)((ulong)uVar21 >> 0x20) * fVar27 + UVar32.y;
			UnityEngine_Transform.set_localPosition(pUVar9,value);
			if (this.carRoot != null) {
				UVar33.w = ((fVar24 * fVar25 - fVar30 * fVar31) - fVar13 * fVar14) - fVar18 * fVar19;
				UVar33.z = (fVar30 * fVar14 + fVar24 * fVar19 + fVar18 * fVar25) - fVar13 * fVar31;
				UVar33.y = (fVar18 * fVar31 + fVar24 * fVar14 + fVar13 * fVar25) - fVar30 * fVar19;
				UVar33.x = (fVar13 * fVar19 + fVar24 * fVar31 + fVar30 * fVar25) - fVar18 * fVar14;
				UnityEngine_Transform.set_localRotation(this.carRoot,UVar33);
				if (this.carRoot != null) {
					fVar29 = p.scale;
					pIVar6 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					value_00.z = *(float *)((long)&pIVar6[1].interfaceType + 4) * fVar29;
					value_00.y = fVar29 * *(float *)&pIVar6[1].interfaceType;
					value_00.x = fVar29 * *(float *)&pIVar6.field_0xc;
					UnityEngine_Transform.set_localScale(this.carRoot,value_00);
					bVar4 = UnityEngine_Object.op_Implicit(this.carBody);
					if (bVar4) {
						fVar15 = this.age;
						fVar31 = p.wobble;
						fVar29 = (float)func_0x05c33a30(fVar15 * 71.0);
						fVar29 = fVar31 * fVar29;
						fVar16 = p.gRoll;
						fVar30 = p.gPitch + fVar29 * 0.45;
						fVar15 = (float)func_0x05c33a30(fVar15 * 58.0 + 1.0);
						pUVar9 = this.carBody;
						fVar16 = fVar16 + fVar31 * 0.6 * fVar15;
						UStack_8c.x = fVar30 * 0.017453292;
						UStack_8c._4_8_ = (ulong)(uint)(fVar16 * 0.017453292) << 0x20;
						UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
						if (pUVar9 == null) goto LAB_029bcae8;
						UnityEngine_Transform.set_localRotation(pUVar9,UVar33);
						pUVar9 = this.carBody;
						if (pUVar9 == null) goto LAB_029bcae8;
						fVar15 = (float)func_0x05c33a30(ABS(fVar30) * 0.017453292);
						fVar30 = (float)func_0x05c33a30(ABS(fVar16) * 0.017453292);
						fVar30 = fVar15 * 2.15 + fVar30 * 0.95 + -0.13;
						fVar15 = 0.0;
						if (0.0 <= fVar30) {
							fVar15 = fVar30;
						}
						auVar3._4_8_ = 0;
						auVar3._0_4_ = fVar29 * 0.01 + fVar15;
						UnityEngine_Transform.set_localPosition(pUVar9,(UnityEngine_Vector3_o)(auVar3 << 0x20));
						if (this.carBody == null) goto LAB_029bcae8;
						value_01.y = 1.0 - p.squash;
						value_01.x = p.squash * 0.45 + 1.0;
						value_01.z = value_01.x;
						UnityEngine_Transform.set_localScale(this.carBody,value_01);
					}
					fVar29 = this.spinFront + p.frontSpin * dt * 57.29578;
					this.spinFront = fVar29;
					fVar15 = p.rearSpin;
					fVar30 = this.spinRear;
					fVar29 = (float)func_0x05c33ab0(fVar29,0x43b40000);
					this.spinFront = fVar29;
					fVar29 = (float)func_0x05c33ab0(fVar30 + fVar15 * dt * 57.29578,0x43b40000);
					pUVar7 = this.steerPivots;
					this.spinRear = fVar29;
					if (pUVar7 != null) {
						lVar11 = 4;
						do {
							uVar2 = (uint)pUVar7.Length;
							uVar12 = lVar11 - 4;
							if ((long)(int)uVar2 <= (long)uVar12) {
								pUVar7 = this.wheels;
								if (pUVar7 != null) {
									lVar11 = 4;
									goto LAB_029bca68;
								}
								break;
							}
							if (uVar2 <= uVar12) goto LAB_029bcb78;
							bVar4 = UnityEngine_Object.op_Implicit(pUVar7[lVar11 + -4]);
							if (bVar4) {
								pUVar7 = this.steerPivots;
								if (pUVar7 == null) break;
								if ((uint)pUVar7.Length <= uVar12) goto LAB_029bcb78;
								pUVar9 = pUVar7[lVar11 + -4];
								UStack_8c.x = 0.0;
								UStack_8c.z = 0.0;
								UStack_8c.y = p.steer * 0.017453292;
								UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
								if (pUVar9 == null) break;
								UnityEngine_Transform.set_localRotation(pUVar9,UVar33);
							}
							pUVar7 = this.steerPivots;
							lVar11 = lVar11 + 1;
						} while (pUVar7 != null);
					}
				}
			}
		}
		goto LAB_029bcae8;
		LAB_029bcb0c:
		if (uVar8 <= uVar12) {
		LAB_029bcb78:
			ThrowIndexOutOfRangeException();
		}
		exists = pUVar10[uVar12];
		bVar4 = UnityEngine_Object.op_Implicit(exists);
		if (bVar4) {
			if (exists == null) goto LAB_029bcae8;
			UnityEngine_Renderer.set_enabled(exists,(bool)(p.visible & 1));
		}
		uVar2 = (uint)pUVar10.Length;
		uVar8 = (ulong)uVar2;
		uVar12 = uVar12 + 1;
		if ((long)(int)uVar2 <= (long)uVar12) {
			return;
		}
		goto LAB_029bcb0c;
		while( true ) {
			if (uVar2 <= uVar12) goto LAB_029bcb78;
			bVar4 = UnityEngine_Object.op_Implicit(pUVar7[lVar11 + -4]);
			if (bVar4) {
				pUVar7 = this.wheels;
				if (pUVar7 == null) break;
				if ((uint)pUVar7.Length <= uVar12) goto LAB_029bcb78;
				pUVar9 = pUVar7[lVar11 + -4];
				pfVar1 = &this.spinFront;
				if (1 < uVar12) {
					pfVar1 = &this.spinRear;
				}
				UStack_8c.y = 0.0;
				UStack_8c.z = 0.0;
				UStack_8c.x = *pfVar1 * 0.017453292;
				UVar33 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
				if (pUVar9 == null) break;
				UnityEngine_Transform.set_localRotation(pUVar9,UVar33);
			}
			pUVar7 = this.wheels;
			lVar11 = lVar11 + 1;
			if (pUVar7 == null) break;
		LAB_029bca68:
			uVar2 = (uint)pUVar7.Length;
			uVar12 = lVar11 - 4;
			if ((long)(int)uVar2 <= (long)uVar12) {
				pUVar10 = this.carRenderers;
				if (pUVar10 != null) {
					if ((int)pUVar10.Length < 1) {
						return;
					}
					uVar12 = 0;
					uVar8 = pUVar10.Length & 0xffffffff;
					goto LAB_029bcb0c;
				}
				break;
			}
		}
		LAB_029bcae8:
		ThrowNullReferenceException();
	}

	private void ResetSkid()
	{
		ulong uVar1;
		UnityEngine_Object_c *pUVar2;
		bool bVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Color__o *pSVar5;
		System_Collections_Generic_List_Vector2__o *pSVar6;
		System_Collections_Generic_List_float__o *pSVar7;
		ulong uVar8;
		System_Collections_Generic_List_int__o *pSVar9;
		System_Int32_array *pSVar10;
		UnityEngine_Mesh_o **ppUVar11;
		UnityEngine_Object_o *pUVar12;
		undefined1 auVar13 [16];
		Il2CppClass *pIStack_38;
		float fStack_30;
		UnityEngine_Vector3_o UStack_2c;

		auVar13._8_8_ = method;
		auVar13._0_8_ = this;
		pSVar4 = this.sVerts;
		if (pSVar4 != null) {
			pSVar4._size = 0;
			pSVar4._version = pSVar4._version + 1;
			pSVar5 = this.sCols;
			if (pSVar5 != null) {
				pSVar5._size = 0;
				pSVar5._version = pSVar5._version + 1;
				pSVar6 = this.sUv;
				if (pSVar6 != null) {
					pSVar6._size = 0;
					pSVar6._version = pSVar6._version + 1;
					pSVar6 = this.sHeat;
					if (pSVar6 != null) {
						pSVar6._size = 0;
						pSVar6._version = pSVar6._version + 1;
						pSVar7 = this.sBirth;
						if (pSVar7 != null) {
							pSVar7._size = 0;
							pSVar7._version = pSVar7._version + 1;
							pSVar9 = this.sTris;
							if (pSVar9 != null) {
								pSVar9._size = 0;
								pSVar9._version = pSVar9._version + 1;
								uVar8 = 0;
								do {
									pSVar10 = this.lastPair;
									if (pSVar10 == null) goto LAB_029bcd9c;
									if ((uint)pSVar10.Length <= uVar8) {
										ThrowIndexOutOfRangeException(auVar13._0_8_,auVar13._8_8_);
									}
									uVar1 = uVar8 + 1;
									pSVar10[uVar8] = -1;
									pUVar2 = UnityEngine_Object_TypeInfo;
									uVar8 = uVar1;
								} while (uVar1 != 4);
								ppUVar11 = &this.skidMesh;
								pUVar12 = *ppUVar11;
								this.hotFrom = 0;
								this.skidDirty = true;
								if (*(int *)&pUVar2.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar3 = UnityEngine_Object.op_Implicit(pUVar12);
								if (!bVar3) {
									pUVar12 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
									UnityEngine_Mesh.ctor(pUVar12);
									if (pUVar12 == null) goto LAB_029bcd9c;
									UnityEngine_Object.set_name(pUVar12,"BurnoutSkid");
									UnityEngine_Object.set_hideFlags(pUVar12,0x34);
									*ppUVar11 = pUVar12;
									func_0x02614f88(ppUVar11,pUVar12);
									if (*ppUVar11 == null) goto LAB_029bcd9c;
									UnityEngine_Mesh.MarkDynamic(*ppUVar11);
								}
								if (*ppUVar11 != null) {
									UnityEngine_Mesh.Clear(*ppUVar11);
									if (*ppUVar11 != null) {
										pIStack_38 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
										fStack_30 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
										UStack_2c.x = 30.0;
										UStack_2c.y = 1.0;
										UStack_2c.z = 30.0;
										UnityEngine_Mesh.set_bounds(*ppUVar11,&pIStack_38);
										bVar3 = UnityEngine_Object.op_Implicit(this.skidFilter);
										if (bVar3) {
											if (this.skidFilter == null) goto LAB_029bcd9c;
											UnityEngine_MeshFilter.set_sharedMesh(this.skidFilter,*ppUVar11);
										}
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_029bcd9c:
		ThrowNullReferenceException();
	}

	private void ReleaseSkidMesh()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *exists;

		ppUVar2 = &this.skidMesh;
		exists = *ppUVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		if (bVar1) {
			bVar1 = UnityEngine_Object.op_Implicit(this.skidFilter);
			if (bVar1) {
				UnityEngine_MeshFilter.set_sharedMesh(this.skidFilter,null);
			}
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				UnityEngine_Object.Destroy(*ppUVar2);
			}
			else {
				UnityEngine_Object.DestroyImmediate(*ppUVar2);
			}
			*ppUVar2 = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)ppUVar2 >> 0xc & 0x3f), ((ulong)ppUVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	private void UpdateSkid(BurnoutFX.Pose p)
	{
		float *pfVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		bool bVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		System_Collections_Generic_List_float__o *__this_00;
		UnityEngine_Mesh_o *pUVar7;
		int iVar8;
		System_Collections_Generic_List_Vector2__o *pSVar9;
		MethodInfo *in_x3;
		UnityEngine_Transform_array *pUVar10;
		System_Int32_array *pSVar11;
		UnityEngine_Vector3_array *pUVar12;
		long lVar13;
		Il2CppRuntimeInterfaceOffsetPair *pIVar14;
		System_Single_array *pSVar15;
		UnityEngine_Object_o *exists;
		ulong uVar16;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		byte bVar17;
		long lVar18;
		float fVar19;
		float fVar20;
		undefined8 in_d1;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float half;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector2_o value;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o dir_00;
		Il2CppClass *pIStack_b8;
		float fStack_b0;
		UnityEngine_Vector3_o UStack_ac;

		exists = this.skidMesh;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(exists);
		if (!bVar3) {
			return;
		}
		bVar3 = UnityEngine_Object.op_Implicit(this.arena);
		if (!bVar3) {
			return;
		}
		if (this.phase == 1) {
			bVar17 = p.skidding & 1;
		}
		else {
			bVar17 = 0;
		}
		bVar3 = false;
		uVar16 = 0;
		lVar18 = 0x28;
		do {
			pUVar10 = this.wheels;
			if (pUVar10 == null) goto LAB_029bd420;
			if ((uint)pUVar10.Length <= uVar16) goto LAB_029bd608;
			__this_01 = pUVar10[uVar16];
			bVar4 = UnityEngine_Object.op_Implicit(__this_01);
			uVar6 = (undefined4)((ulong)in_d1 >> 0x20);
			if (!bVar4) goto LAB_029bd394;
			if ((bVar17 == 0) || (1 < uVar16)) {
				if (bVar17 == 0) goto LAB_029bcfe8;
			}
			else {
				in_d1 = 0;
				uVar6 = 0;
				if (p.slide <= 18.0) {
		LAB_029bcfe8:
					pSVar11 = this.lastPair;
					if (pSVar11 != null) {
						if ((uint)pSVar11.Length <= uVar16) goto LAB_029bd608;
						pSVar11[uVar16] = -1;
						goto LAB_029bd394;
					}
					goto LAB_029bd420;
				}
			}
			if (__this_01 == null) goto LAB_029bd420;
			__this_02 = this.arena;
			UVar27 = UnityEngine_Transform.get_position(__this_01);
			if (__this_02 == null) goto LAB_029bd420;
			UVar27 = UnityEngine_Transform.InverseTransformPoint(__this_02,UVar27);
			in_d1 = CONCAT44(uVar6,UVar27.y);
			pSVar11 = this.lastPair;
			if (pSVar11 == null) goto LAB_029bd420;
			if ((uint)pSVar11.Length <= uVar16) goto LAB_029bd608;
			pUVar12 = this.lastPos;
			if (pSVar11[uVar16] == -1) {
		LAB_029bd0d0:
				if (pUVar12 == null) goto LAB_029bd420;
				if ((uint)pUVar12.Length <= uVar16) {
		LAB_029bd608:
					ThrowIndexOutOfRangeException();
				}
				pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
				pfVar1[-2] = UVar27.x;
				pfVar1[-1] = 0.012;
				*pfVar1 = UVar27.z;
				pSVar11 = this.lastPair;
				if (pSVar11 == null) goto LAB_029bd420;
				if ((uint)pSVar11.Length <= uVar16) goto LAB_029bd608;
				pSVar11[uVar16] = -2;
			}
			else {
				if (pUVar12 == null) goto LAB_029bd420;
				if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
				pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
				fVar19 = pfVar1[-2];
				fVar23 = *pfVar1;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar19 = UVar27.x - fVar19;
				fVar23 = UVar27.z - fVar23;
				in_d1 = 0;
				fVar22 = SQRT(fVar19 * fVar19 + fVar23 * fVar23);
				if (0.16 <= fVar22) {
					if (2.5 < fVar22) {
						pUVar12 = this.lastPos;
						goto LAB_029bd0d0;
					}
					if (!bVar3) {
						if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					lVar13 = *(long *)&Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets.offset;
					if (lVar13 == 0) goto LAB_029bd420;
					if (*(uint *)(lVar13 + 0x18) <= uVar16) goto LAB_029bd608;
					pSVar11 = this.lastPair;
					if (pSVar11 == null) goto LAB_029bd420;
					if ((uint)pSVar11.Length <= uVar16) goto LAB_029bd608;
					fVar19 = fVar19 / fVar22;
					fVar25 = 0.0 / fVar22;
					half = *(float *)(lVar13 + uVar16 * 4 + 0x20) * 0.5;
					fVar23 = fVar23 / fVar22;
					if (pSVar11[uVar16] == -2) {
						pUVar12 = this.lastPos;
						if (pUVar12 == null) goto LAB_029bd420;
						if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
						pSVar15 = this.lastV;
						if (pSVar15 == null) goto LAB_029bd420;
						if ((uint)pSVar15.Length <= uVar16) goto LAB_029bd608;
						pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
						centre.z = *pfVar1;
						pSVar15[uVar16] = 0.0;
						centre.x = pfVar1[-2];
						centre.y = pfVar1[-1];
						dir.y = fVar25;
						dir.x = fVar19;
						dir.z = fVar23;
						Courtwork_FX_BurnoutFX.AddPair(this,(int)uVar16,centre,dir,half,0.0,true,in_x3);
						pUVar12 = this.lastDir;
						if (pUVar12 == null) goto LAB_029bd420;
						if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
						pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
						pfVar1[-2] = fVar19;
						pfVar1[-1] = fVar25;
						*pfVar1 = fVar23;
					}
					pUVar12 = this.lastDir;
					if (pUVar12 == null) goto LAB_029bd420;
					if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
					pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
					fVar26 = pfVar1[-2];
					fVar20 = pfVar1[-1];
					fVar24 = *pfVar1;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar20 = fVar25 + fVar20;
					fVar24 = fVar23 + fVar24;
					fVar26 = fVar19 + fVar26;
					fVar21 = SQRT(fVar26 * fVar26 + fVar20 * fVar20 + fVar24 * fVar24);
					if (fVar21 <= 1e-05) {
						pIVar14 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar26 = *(float *)&pIVar14.interfaceType;
						fVar20 = *(float *)((long)&pIVar14.interfaceType + 4);
						fVar24 = (float)pIVar14.offset;
					}
					else {
						fVar26 = fVar26 / fVar21;
						fVar20 = fVar20 / fVar21;
						fVar24 = fVar24 / fVar21;
					}
					pSVar15 = this.lastV;
					if (pSVar15 == null) goto LAB_029bd420;
					if ((uint)pSVar15.Length <= uVar16) goto LAB_029bd608;
					pSVar15[uVar16] = fVar22 / 1.1 + pSVar15[uVar16];
					pSVar15 = this.lastV;
					if (pSVar15 == null) goto LAB_029bd420;
					if ((uint)pSVar15.Length <= uVar16) goto LAB_029bd608;
					UVar27.y = 0.012;
					in_d1 = 0;
					dir_00.y = fVar20;
					dir_00.x = fVar26;
					dir_00.z = fVar24;
					Courtwork_FX_BurnoutFX.AddPair(this,(int)uVar16,UVar27,dir_00,half,pSVar15[uVar16],false,in_x3);
					pUVar12 = this.lastDir;
					if (pUVar12 == null) goto LAB_029bd420;
					if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
					pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
					*pfVar1 = fVar23;
					pfVar1[-2] = fVar19;
					pfVar1[-1] = fVar25;
					pUVar12 = this.lastPos;
					if (pUVar12 == null) goto LAB_029bd420;
					if ((uint)pUVar12.Length <= uVar16) goto LAB_029bd608;
					pfVar1 = (float *)((long)pUVar12.m_Items + lVar18 + -0x20);
					pfVar1[-2] = UVar27.x;
					pfVar1[-1] = 0.012;
					*pfVar1 = UVar27.z;
				}
			}
		LAB_029bd394:
			lVar18 = lVar18 + 0xc;
			uVar16 = uVar16 + 1;
		} while (lVar18 != 0x58);
		__this_00 = this.sBirth;
		if (__this_00 != null) {
			iVar8 = this.hotFrom;
			bVar3 = false;
			do {
				if (__this_00._size <= iVar8) {
		LAB_029bd42c:
					iVar8 = this.hotFrom;
					if (iVar8 < __this_00._size) goto LAB_029bd440;
					goto LAB_029bd4b0;
				}
				fVar23 = this.age;
				fVar19 = System_Collections_Generic_List<float>.get_Item(__this_00,iVar8,null);
				if (fVar23 - fVar19 < 0.8) {
					__this_00 = this.sBirth;
					if (__this_00 != null) goto LAB_029bd42c;
					break;
				}
				if (this.sHeat == null) break;
				System_Collections_Generic_List<Vector2>.set_Item(this.sHeat,this.hotFrom, (UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType, 0x0);
				__this_00 = this.sBirth;
				bVar3 = true;
				iVar8 = this.hotFrom + 1;
				this.hotFrom = iVar8;
			} while (__this_00 != null);
		}
		goto LAB_029bd420;
		while( true ) {
			value.x = (1.0 - fVar19) * (1.0 - fVar19);
			value.y = 0.0;
			System_Collections_Generic_List<Vector2>.set_Item(this.sHeat,iVar8,value,null);
			__this_00 = this.sBirth;
			if (__this_00 == null) goto LAB_029bd420;
			iVar8 = iVar8 + 1;
			if (__this_00._size <= iVar8) break;
		LAB_029bd440:
			fVar23 = this.age;
			fVar19 = System_Collections_Generic_List<float>.get_Item(__this_00,iVar8,null);
			fVar23 = (fVar23 - fVar19) / 0.8;
			fVar19 = 0.0;
			if ((0.0 <= fVar23) && (fVar19 = fVar23, 1.0 < fVar23)) {
				fVar19 = 1.0;
			}
			if (this.sHeat == null) goto LAB_029bd420;
		}
		bVar3 = true;
		LAB_029bd4b0:
		if (this.skidDirty == false) {
			if (!bVar3) {
				return;
			}
			if (this.sVerts != null) {
				if (this.sVerts._size < 1) {
					return;
				}
				pUVar7 = this.skidMesh;
				if (pUVar7 != null) {
					pSVar9 = this.sHeat;
					uVar6 = FUN_03140098(pSVar9,0,pSVar9,0);
					pMVar2 = Method_UnityEngine_Mesh_SetUvsImpl<Vector2>__;
					if (*(long *)(Method_UnityEngine_Mesh_SetUvsImpl<Vector2>__ + 0x38) == 0) {
						func_0x02614fd4(&UnityEngine_Debug_TypeInfo,1,2,pSVar9,0,uVar6,0);
						func_0x02614fd4(&"The uv index is invalid. Must be in the range 0 to 7.");
						if (*(long *)(pMVar2 + 0x38) == 0) {
							func_0x02650e78(pMVar2);
						}
					}
					uVar5 = FUN_058e97b4(1,0);
					FUN_0311dce0(pUVar7,uVar5,0,2,pSVar9,0,uVar6,0);
					return;
				}
			}
		}
		else if (this.skidMesh != null) {
			UnityEngine_Mesh.SetVertices(this.skidMesh,this.sVerts);
			if (this.skidMesh != null) {
				UnityEngine_Mesh.SetColors(this.skidMesh,this.sCols);
				if (this.skidMesh != null) {
					UnityEngine_Mesh.SetUVs(this.skidMesh,0,this.sUv);
					if (this.skidMesh != null) {
						UnityEngine_Mesh.SetUVs(this.skidMesh,1,this.sHeat);
						if (this.skidMesh != null) {
							UnityEngine_Mesh.SetTriangles(this.skidMesh,this.sTris,0,false);
							if (this.skidMesh != null) {
								pIStack_b8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
								fStack_b0 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
								UStack_ac.x = 30.0;
								UStack_ac.y = 1.0;
								UStack_ac.z = 30.0;
								UnityEngine_Mesh.set_bounds(this.skidMesh,&pIStack_b8);
								this.skidDirty = false;
								return;
							}
						}
					}
				}
			}
		}
		LAB_029bd420:
		ThrowNullReferenceException();
	}

	private void AddPair(int wheel, Vector3 centre, Vector3 dir, float half, float v, bool first)
	{
		int item;
		int iVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		System_Collections_Generic_List_Vector3__o *pSVar4;
		System_Collections_Generic_List_Color__o *pSVar5;
		System_Collections_Generic_List_Vector2__o *pSVar6;
		System_Collections_Generic_List_float__o *pSVar7;
		System_Collections_Generic_List_int__o *pSVar8;
		Il2CppClass *pIVar9;
		UnityEngine_Vector3_array *pUVar10;
		UnityEngine_Color_array *pUVar11;
		UnityEngine_Vector2_array *pUVar12;
		System_Single_array *pSVar13;
		System_Int32_array *pSVar14;
		long lVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o item_00;
		UnityEngine_Vector3_o item_01;
		UnityEngine_Vector2_o item_02;

		if (this.sVerts != null) {
			item = this.sVerts._size;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pIVar9 = Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar9 == null) goto LAB_029bde24;
			if (*(uint *)&pIVar9.namespaze <= (uint)wheel) goto LAB_029bde28;
			pSVar4 = this.sVerts;
			if (pSVar4 == null) goto LAB_029bde24;
			lVar15 = (long)wheel;
			pUVar10 = pSVar4._items;
			fVar16 = *(float *)((long)&(pIVar9.byval_arg).data + lVar15 * 4);
			pSVar4._version = pSVar4._version + 1;
			if (pUVar10 == null) goto LAB_029bde24;
			fVar18 = dir.z * half;
			uVar2 = pSVar4._size;
			fVar17 = -(dir.x * half);
			item_00.x = centre.x - fVar18;
			item_00.y = centre.y - half * 0.0;
			item_00.z = centre.z - fVar17;
			if (uVar2 < (uint)pUVar10.Length) {
				pSVar4._size = uVar2 + 1;
				if ((uint)pUVar10.Length <= uVar2) goto LAB_029bde28;
				pUVar10[(int)uVar2].x = item_00.x;
				pUVar10[(int)uVar2].y = item_00.y;
				pUVar10[(int)uVar2].z = item_00.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_00,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector3>_Add__;
			pSVar4 = this.sVerts;
			if (pSVar4 == null) goto LAB_029bde24;
			pUVar10 = pSVar4._items;
			pSVar4._version = pSVar4._version + 1;
			if (pUVar10 == null) goto LAB_029bde24;
			item_01.x = centre.x + fVar18;
			item_01.y = centre.y + half * 0.0;
			uVar2 = pSVar4._size;
			item_01.z = centre.z + fVar17;
			if (uVar2 < (uint)pUVar10.Length) {
				pSVar4._size = uVar2 + 1;
				if ((uint)pUVar10.Length <= uVar2) goto LAB_029bde28;
				pUVar10[(int)uVar2].x = item_01.x;
				pUVar10[(int)uVar2].y = item_01.y;
				pUVar10[(int)uVar2].z = item_01.z;
			}
			else {
				System_Collections_Generic_List<Vector3>.AddWithResize(pSVar4,item_01,*(MethodInfo_35C4B08 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
			pSVar5 = this.sCols;
			if (pSVar5 == null) goto LAB_029bde24;
			pUVar11 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pUVar11 == null) goto LAB_029bde24;
			uVar2 = pSVar5._size;
			if (uVar2 < (uint)pUVar11.Length) {
				pSVar5._size = uVar2 + 1;
				if ((uint)pUVar11.Length <= uVar2) goto LAB_029bde28;
				pUVar11[(int)uVar2].r = 0.0;
				pUVar11[(int)uVar2].g = 0.0;
				pUVar11[(int)uVar2].b = 0.0;
				pUVar11[(int)uVar2].a = fVar16;
			}
			else {
				System_Collections_Generic_List<Color>.AddWithResize(pSVar5,(UnityEngine_Color_o)(ZEXT416((uint)fVar16) << 0x60), *(MethodInfo_34A2A74 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Color>_Add__;
			pSVar5 = this.sCols;
			if (pSVar5 == null) goto LAB_029bde24;
			pUVar11 = pSVar5._items;
			pSVar5._version = pSVar5._version + 1;
			if (pUVar11 == null) goto LAB_029bde24;
			uVar2 = pSVar5._size;
			if (uVar2 < (uint)pUVar11.Length) {
				pSVar5._size = uVar2 + 1;
				if ((uint)pUVar11.Length <= uVar2) goto LAB_029bde28;
				pUVar11[(int)uVar2].r = 0.0;
				pUVar11[(int)uVar2].g = 0.0;
				pUVar11[(int)uVar2].b = 0.0;
				pUVar11[(int)uVar2].a = fVar16;
			}
			else {
				System_Collections_Generic_List<Color>.AddWithResize(pSVar5,(UnityEngine_Color_o)(ZEXT416((uint)fVar16) << 0x60), *(MethodInfo_34A2A74 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
			pSVar6 = this.sUv;
			if (pSVar6 == null) goto LAB_029bde24;
			pUVar12 = pSVar6._items;
			pSVar6._version = pSVar6._version + 1;
			if (pUVar12 == null) goto LAB_029bde24;
			uVar2 = pSVar6._size;
			if (uVar2 < (uint)pUVar12.Length) {
				pSVar6._size = uVar2 + 1;
				if ((uint)pUVar12.Length <= uVar2) goto LAB_029bde28;
				pUVar12[(int)uVar2].x = 0.0;
				pUVar12[(int)uVar2].y = v;
			}
			else {
				System_Collections_Generic_List<Vector2>.AddWithResize(pSVar6,(UnityEngine_Vector2_o)((ulong)(uint)v << 0x20), *(MethodInfo_35C28CC **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
			pSVar6 = this.sUv;
			if (pSVar6 == null) goto LAB_029bde24;
			pUVar12 = pSVar6._items;
			pSVar6._version = pSVar6._version + 1;
			if (pUVar12 == null) goto LAB_029bde24;
			uVar2 = pSVar6._size;
			if (uVar2 < (uint)pUVar12.Length) {
				pSVar6._size = uVar2 + 1;
				if ((uint)pUVar12.Length <= uVar2) goto LAB_029bde28;
				pUVar12[(int)uVar2].x = 1.0;
				pUVar12[(int)uVar2].y = v;
			}
			else {
				item_02.y = v;
				item_02.x = 1.0;
				System_Collections_Generic_List<Vector2>.AddWithResize(pSVar6,item_02,*(MethodInfo_35C28CC **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
			pSVar6 = this.sHeat;
			if (pSVar6 == null) goto LAB_029bde24;
			pUVar12 = pSVar6._items;
			pSVar6._version = pSVar6._version + 1;
			if (pUVar12 == null) goto LAB_029bde24;
			uVar2 = pSVar6._size;
			if (uVar2 < (uint)pUVar12.Length) {
				pSVar6._size = uVar2 + 1;
				if ((uint)pUVar12.Length <= uVar2) goto LAB_029bde28;
				pUVar12[(int)uVar2].x = 1.0;
				pUVar12[(int)uVar2].y = 0.0;
			}
			else {
				System_Collections_Generic_List<Vector2>.AddWithResize(pSVar6,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<Vector2>_Add__;
			pSVar6 = this.sHeat;
			if (pSVar6 == null) goto LAB_029bde24;
			pUVar12 = pSVar6._items;
			pSVar6._version = pSVar6._version + 1;
			if (pUVar12 == null) goto LAB_029bde24;
			uVar2 = pSVar6._size;
			if (uVar2 < (uint)pUVar12.Length) {
				pSVar6._size = uVar2 + 1;
				if ((uint)pUVar12.Length <= uVar2) goto LAB_029bde28;
				pUVar12[(int)uVar2].x = 1.0;
				pUVar12[(int)uVar2].y = 0.0;
			}
			else {
				System_Collections_Generic_List<Vector2>.AddWithResize(pSVar6,(UnityEngine_Vector2_o)0x3f800000, *(MethodInfo_35C28CC **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<float>_Add__;
			pSVar7 = this.sBirth;
			if (pSVar7 == null) goto LAB_029bde24;
			pSVar13 = pSVar7._items;
			fVar16 = this.age;
			pSVar7._version = pSVar7._version + 1;
			if (pSVar13 == null) goto LAB_029bde24;
			uVar2 = pSVar7._size;
			if (uVar2 < (uint)pSVar13.Length) {
				pSVar7._size = uVar2 + 1;
				if ((uint)pSVar13.Length <= uVar2) goto LAB_029bde28;
				pSVar13[(int)uVar2] = fVar16;
			}
			else {
				System_Collections_Generic_List<float>.AddWithResize(pSVar7,fVar16,*(MethodInfo_3588C10 **)(*(long *)(pMVar3 + 0x38) + 0x58));
			}
			pMVar3 = Method_System_Collections_Generic_List<float>_Add__;
			pSVar7 = this.sBirth;
			if (pSVar7 == null) goto LAB_029bde24;
			pSVar13 = pSVar7._items;
			fVar16 = this.age;
			pSVar7._version = pSVar7._version + 1;
			if (pSVar13 == null) goto LAB_029bde24;
			uVar2 = pSVar7._size;
			if (uVar2 < (uint)pSVar13.Length) {
				pSVar7._size = uVar2 + 1;
				if ((uint)pSVar13.Length <= uVar2) goto LAB_029bde28;
				pSVar13[(int)uVar2] = fVar16;
				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			}
			else {
				System_Collections_Generic_List<float>.AddWithResize(pSVar7,fVar16,*(MethodInfo_3588C10 **)(*(long *)(pMVar3 + 0x38) + 0x58));
				pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
			}
			Method_System_Collections_Generic_List<int>_Add__ = pMVar3;
			if (!first) {
				pSVar14 = this.lastPair;
				if (pSVar14 == null) goto LAB_029bde24;
				if ((uint)pSVar14.Length <= (uint)wheel) goto LAB_029bde28;
				iVar1 = pSVar14[lVar15];
				if (-1 < iVar1) {
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = iVar1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					iVar1 = iVar1 + 1;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = iVar1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = iVar1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,iVar1,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = item + 1;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,item + 1,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
					pMVar3 = Method_System_Collections_Generic_List<int>_Add__;
					pSVar8 = this.sTris;
					if (pSVar8 == null) goto LAB_029bde24;
					pSVar14 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar14 == null) goto LAB_029bde24;
					uVar2 = pSVar8._size;
					if (uVar2 < (uint)pSVar14.Length) {
						pSVar8._size = uVar2 + 1;
						if ((uint)pSVar14.Length <= uVar2) goto LAB_029bde28;
						pSVar14[(int)uVar2] = item;
					}
					else {
						System_Collections_Generic_List<int>.AddWithResize(pSVar8,item,*(MethodInfo_34DA930 **)(*(long *)(pMVar3 + 0x38) + 0x58));
					}
				}
			}
			pSVar14 = this.lastPair;
			if (pSVar14 != null) {
				if ((uint)wheel < (uint)pSVar14.Length) {
					pSVar14[lVar15] = item;
					this.skidDirty = true;
					return;
				}
		LAB_029bde28:
				ThrowIndexOutOfRangeException();
			}
		}
		LAB_029bde24:
		ThrowNullReferenceException();
	}

	private float SkidFade()
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;

		if (this.phase == 1) {
			fVar2 = 1.0;
		}
		else if (this.phase == 3) {
			fVar2 = 0.0;
		}
		else {
			fVar2 = this.fadeClock;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088(Courtwork_FX_BurnoutFX_TypeInfo,method);
			}
			fVar1 = (fVar2 + -0.25) / 1.3125;
			fVar2 = 0.0;
			if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
				fVar2 = 1.0;
			}
			fVar2 = 1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2));
		}
		return fVar2;
	}

	private float get_Gone()
	{
		return this.exitAt + 0.95;
	}

	public void Tick(float dt)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		Courtwork_FX_BurnoutFX_Pose_o *p;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar7;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		MethodInfo *in_x2;
		MethodInfo *pMVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		ulong uVar10;
		longlong lVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_ParticleSystem_array *pUVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		Courtwork_FX_BurnoutFX_Pose_o CStack_264;
		Courtwork_FX_BurnoutFX_Pose_o CStack_210;
		Courtwork_FX_BurnoutFX_Pose_o CStack_1bc;
		Courtwork_FX_BurnoutFX_Pose_o CStack_168;
		Courtwork_FX_BurnoutFX_Pose_o CStack_114;
		Courtwork_FX_BurnoutFX_Pose_o CStack_c0;

		CStack_c0.heading.z = 0.0;
		CStack_c0.gPitch = 0.0;
		CStack_c0.gRoll = 0.0;
		CStack_c0.tiltPitch = 0.0;
		CStack_c0.tiltRoll = 0.0;
		CStack_c0.steer = 0.0;
		CStack_c0.slide = 0.0;
		CStack_c0.hop = 0.0;
		CStack_c0.squash = 0.0;
		CStack_c0.rearSpin = 0.0;
		CStack_c0.frontSpin = 0.0;
		CStack_c0.speed = 0.0;
		CStack_c0.scale = 0.0;
		CStack_c0.heading.x = 0.0;
		CStack_c0.heading.y = 0.0;
		CStack_c0.wobble = 0.0;
		CStack_c0.visible = false;
		CStack_c0.grounded = false;
		CStack_c0.skidding = false;
		CStack_c0._71_1_ = 0;
		CStack_c0.pos.z = 0.0;
		CStack_c0.yaw = 0.0;
		CStack_c0.pos.x = 0.0;
		CStack_c0.pos.y = 0.0;
		if (this.phase == 0) {
			return;
		}
		if (this.phase == 3) {
			return;
		}
		fVar16 = 0.0;
		if (0.0 <= dt) {
			fVar16 = dt;
		}
		fVar15 = fVar16 + this.age;
		this.age = fVar15;
		if (this.manualSimulation != false) {
			__this_00 = this.running;
			if (__this_00 != null) {
				iVar4 = 0;
				bVar3 = false;
				do {
					if (__this_00._size <= iVar4) {
						fVar15 = this.age;
						bVar3 = !bVar3;
						goto LAB_029be054;
					}
					in_x2 = 0x0;
					exists =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar4, 0x0);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						if ((this.running == null) || (pUVar5 =  System_Collections_Generic_List<__Canon>.get_Item(this.running,iVar4, 0x0), pUVar5 == null)) break;
						in_x2 = 0x0;
						UnityEngine_ParticleSystem.Simulate(pUVar5,fVar16,true,false,false);
					}
					__this_00 = this.running;
					iVar4 = iVar4 + 1;
				} while (__this_00 != null);
			}
			goto LAB_029be03c;
		}
		bVar3 = true;
		LAB_029be054:
		Courtwork_FX_BurnoutFX.Eval(this,fVar15,&CStack_c0,in_x2);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_114,&CStack_c0);
		Courtwork_FX_BurnoutFX.ApplyPose(this,&CStack_114,fVar16,pMVar8);
		pUVar12 = this.carRoot;
		if ((bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(pUVar12);
		if (bVar3) {
			pUVar12 = this.carRoot;
		}
		else {
			pUVar12 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar12 == null) goto LAB_029be03c;
		UVar19 = UnityEngine_Transform.get_position(pUVar12);
		if ((fVar16 <= 1e-05) || (this.hasPrev == false)) {
			pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar15 = *(float *)&pIVar9.interfaceType;
			fVar17 = *(float *)((long)&pIVar9.interfaceType + 4);
			fVar18 = (float)pIVar9.offset;
		}
		else {
			fVar15 = (UVar19.x - (this.prevCarPos).x) / fVar16;
			fVar17 = (UVar19.y - (this.prevCarPos).y) / fVar16;
			fVar18 = (UVar19.z - (this.prevCarPos).z) / fVar16;
		}
		(this.prevCarPos).x = UVar19.x;
		(this.prevCarPos).y = UVar19.y;
		(this.prevCarPos).z = UVar19.z;
		this.hasPrev = true;
		Courtwork_FX_BurnoutFX.FireEvents(this,p,pMVar8);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_168,&CStack_c0);
		UVar19.y = fVar17;
		UVar19.x = fVar15;
		UVar19.z = fVar18;
		Courtwork_FX_BurnoutFX.UpdateEmission(this,&CStack_168,UVar19,pMVar8);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_1bc,&CStack_c0);
		Courtwork_FX_BurnoutFX.UpdateSkid(this,&CStack_1bc,pMVar8);
		if (this.phase == 2) {
			fVar16 = fVar16 + this.fadeClock;
			this.fadeClock = fVar16;
			pMVar8 = method_00;
			if (fVar16 < 1.75) {
		LAB_029be200:
				if (fVar16 < 2.4) goto LAB_029be210;
			}
			else {
				iVar4 = Courtwork_FX_BurnoutFX.LiveParticleCount(this,method_00);
				pMVar8 = extraout_x1;
				if (iVar4 != 0) {
					fVar16 = this.fadeClock;
					goto LAB_029be200;
				}
			}
			this.phase = 3;
			Courtwork_FX_BurnoutFX.SetAllRates(this,0.0,pMVar8);
			pMVar8 = 0x54;
			func_0x05c33a00(&CStack_210,&CStack_c0);
			Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_210,pMVar8);
			pUVar13 = this.allSystems;
			if (pUVar13 == null) {
		LAB_029be03c:
				ThrowNullReferenceException();
			}
			pMVar8 = extraout_x1_00;
			if (0 < (int)pUVar13.Length) {
				uVar14 = 0;
				uVar10 = pUVar13.Length & 0xffffffff;
				do {
					pUVar5 = pUVar13[uVar14];
					bVar3 = UnityEngine_Object.op_Implicit(pUVar5);
					pMVar8 = extraout_x1_01;
					if (bVar3) {
						if (pUVar5 == null) goto LAB_029be03c;
						UnityEngine_ParticleSystem.Clear(pUVar5,true);
						pMVar8 = extraout_x1_02;
					}
					uVar1 = (uint)pUVar13.Length;
					uVar10 = (ulong)uVar1;
					uVar14 = uVar14 + 1;
				} while ((long)uVar14 < (long)(int)uVar1);
			}
			Courtwork_FX_BurnoutFX.ReleaseSkidMesh(this,pMVar8);
			if (this.destroyWhenDone != false) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if (bVar3) {
					pUVar6 = UnityEngine_Component.get_gameObject(this);
					uVar7 = 0;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar7 = extraout_x1_04;
					}
					lVar11 = 0;
					if (pUVar6 != null) {
						lVar11 = pUVar6.m_CachedPtr;
					}
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b9db8 == (code *)0x0) {
						pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam00000000063b9db8)(0,lVar11);
					return;
				}
			}
		}
		else {
			if ((this.phase == 1) && (this.exitAt + 0.95 <= this.age)) {
				this.phase = 2;
				this.fadeClock = 0.0;
				Courtwork_FX_BurnoutFX.CutLifetimes(this,1.5,method_00);
			}
		LAB_029be210:
			pMVar8 = 0x54;
			func_0x05c33a00(&CStack_264,&CStack_c0);
			Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_264,pMVar8);
		}
		return;
	}

	private int LiveParticleCount()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		MethodInfo *in_x2;
		UnityEngine_ParticleSystem_array *pUVar5;
		int iVar6;
		UnityEngine_ParticleSystem_o *exists;
		long lVar7;
		ulong uVar8;

		pUVar5 = this.allSystems;
		if (pUVar5 != null) {
			iVar6 = 0;
			bVar2 = false;
			lVar7 = 4;
			do {
				uVar1 = (uint)pUVar5.Length;
				uVar8 = lVar7 - 4;
				if ((long)(int)uVar1 <= (long)uVar8) {
					return iVar6;
				}
				if (uVar1 <= uVar8) {
		LAB_029bf1e4:
					ThrowIndexOutOfRangeException();
				}
				exists = pUVar5[lVar7 + -4];
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Implicit(exists);
				if (bVar3) {
					pUVar5 = this.allSystems;
					if (pUVar5 == null) break;
					if ((uint)pUVar5.Length <= uVar8) goto LAB_029bf1e4;
					bVar3 = Courtwork_FX_BurnoutFX.IsPin(this,pUVar5[lVar7 + -4],in_x2);
					if (!bVar3) {
						pUVar5 = this.allSystems;
						if (pUVar5 == null) break;
						if ((uint)pUVar5.Length <= uVar8) goto LAB_029bf1e4;
						if (pUVar5[lVar7 + -4] == null) break;
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(pUVar5[lVar7 + -4]);
						iVar6 = iVar4 + iVar6;
					}
				}
				pUVar5 = this.allSystems;
				lVar7 = lVar7 + 1;
			} while (pUVar5 != null);
		}
		ThrowNullReferenceException();
	}

	private void CutLifetimes(float maxRemaining)
	{
		bool bVar1;
		ulonglong uVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		UnityEngine_ParticleSystem_Particle_array *pUVar6;
		MethodInfo *in_x2;
		ulong uVar7;
		MethodInfo *pMVar8;
		long lVar9;
		UnityEngine_ParticleSystem_o *__this_00;
		UnityEngine_ParticleSystem_array *pUVar10;
		ulong uVar11;

		pUVar10 = this.allSystems;
		if (pUVar10 != null) {
			if (0 < (int)pUVar10.Length) {
				bVar1 = false;
				uVar11 = 0;
				uVar7 = pUVar10.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar11) {
		LAB_029bf0d4:
						ThrowIndexOutOfRangeException();
					}
					__this_00 = pUVar10[uVar11];
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(__this_00);
					if (bVar3) {
						if (__this_00 == null) goto LAB_029bf0d8;
						iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
						if ((iVar4 != 0) && (bVar3 = Courtwork_FX_BurnoutFX.IsPin(this,__this_00,in_x2), !bVar3)) {
							if ((this.particleBuffer == null) || (uVar2 = this.particleBuffer.Length, iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00), (int)uVar2 < iVar4)) {
								iVar4 = UnityEngine_ParticleSystem.get_particleCount(__this_00);
								uVar5 = iVar4 - 1U | (int)(iVar4 - 1U) >> 0x10;
								uVar5 = uVar5 | (int)uVar5 >> 8;
								uVar5 = uVar5 | (int)uVar5 >> 4;
								uVar5 = uVar5 | (int)uVar5 >> 2;
								pUVar6 =  func_0x02614ff8(UnityEngine_ParticleSystem_Particle___TypeInfo, (uVar5 | (int)uVar5 >> 1) + 1);
								this.particleBuffer = pUVar6;
								func_0x02614f88(&this.particleBuffer,pUVar6);
							}
							uVar5 = UnityEngine_ParticleSystem.GetParticles(__this_00,this.particleBuffer);
							in_x2 = (ulong)uVar5;
							if (0 < (int)uVar5) {
								pMVar8 = 0x0;
								lVar9 = 0x8c;
								do {
									pUVar6 = this.particleBuffer;
									if (pUVar6 == null) goto LAB_029bf0d8;
									if ((ulong)(uint)pUVar6.Length <= pMVar8) goto LAB_029bf0d4;
									if (maxRemaining < *(float *)((long)pUVar6.m_Items + lVar9 + -0x20)) {
										*(float *)((long)pUVar6.m_Items + lVar9 + -0x20) = maxRemaining;
									}
									pMVar8 = pMVar8 + 1;
									lVar9 = lVar9 + 0x84;
								} while (in_x2 != pMVar8);
							}
							UnityEngine_ParticleSystem.SetParticles(__this_00,this.particleBuffer,uVar5);
						}
					}
					uVar5 = (uint)pUVar10.Length;
					uVar7 = (ulong)uVar5;
					uVar11 = uVar11 + 1;
				} while ((long)uVar11 < (long)(int)uVar5);
			}
			return;
		}
		LAB_029bf0d8:
		ThrowNullReferenceException();
	}

	private bool IsPin(ParticleSystem ps)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_ParticleSystem_array *pUVar4;
		UnityEngine_ParticleSystem_o *x;
		ulong uVar5;

		pUVar4 = this.pins;
		if (pUVar4 != null) {
			uVar5 = 0;
			bVar2 = false;
			do {
				uVar1 = (uint)pUVar4.Length;
				if ((long)(int)uVar1 <= (long)uVar5) {
		LAB_029c0820:
					return (long)uVar5 < (long)(int)uVar1;
				}
				x = pUVar4[uVar5];
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar3 = UnityEngine_Object.op_Equality(x,ps);
				if (bVar3) goto LAB_029c0820;
				pUVar4 = this.pins;
				uVar5 = uVar5 + 1;
			} while (pUVar4 != null);
		}
		ThrowNullReferenceException();
	}

	private Vector3 W(Vector3 arenaLocal)
	{
		UnityEngine_Vector3_o UVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		long lVar3;
		UnityEngine_Transform_o *pUVar4;
		float fVar5;
		undefined8 unaff_d9;
		undefined8 uStack_38;
		float fStack_30;
		float fStack_2c;

		fVar5 = arenaLocal.x;
		fStack_30 = (float)unaff_d9;
		fStack_2c = (float)((ulong)unaff_d9 >> 0x20);
		pUVar4 = this.arena;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Implicit(pUVar4);
		if (bVar2) {
			pUVar4 = this.arena;
		}
		else {
			pUVar4 = UnityEngine_Component.get_transform(this);
		}
		fStack_30 = 0.0;
		uStack_38 = 0;
		fStack_2c = fVar5;
		if (pUVar4 == null) {
			ThrowNullReferenceException(0,0);
		}
		lVar3 = pUVar4.m_CachedPtr;
		if (lVar3 != 0) {
			if (pcRam00000000063ba3a0 == (code *)0x0) {
				pcRam00000000063ba3a0 = (code *)func_0x02614fa0(&UNK_01192370 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			(*pcRam00000000063ba3a0)(lVar3,&fStack_2c,&uStack_38);
			UVar1.z = fStack_30;
			UVar1.x = (float)(undefined4)uStack_38;
			UVar1.y = (float)uStack_38._4_4_;
			return UVar1;
		}
		FUN_05931ee8(pUVar4,0);
	}

	private static void Emit(ParticleSystem ps, int n, Vector3 worldPos)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		Il2CppClass *pIVar2;
		undefined1 auStack_c0 [128];

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(ps);
		if (bVar1) {
			if ((ps != null) && (this = UnityEngine_Component.get_transform(ps), this != null)) {
				UnityEngine_Transform.set_position(this,worldPos);
				FUN_059990f8(ps,n);
				if (*(int *)&UnityEngine_ParticleSystem_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar2 = UnityEngine_ParticleSystem_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar2 != null) {
					func_0x05c33a50(auStack_c0,0,0x90);
					(*(code *)pIVar2.namespaze) (pIVar2.element_class,ps,auStack_c0,n,0,*(undefined8 *)&(pIVar2.byval_arg).bits);
				}
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void FireEvents(BurnoutFX.Pose p)
	{
		UnityEngine_Vector3_o *pUVar1;
		bool bVar2;
		ulong uVar3;
		UnityEngine_Vector3_c *pUVar4;
		bool bVar5;
		bool bVar6;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_00;
		Courtwork_FX_BurnoutFX_Pose_o *method_00;
		MethodInfo *method_01;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_02;
		MethodInfo *method_04;
		MethodInfo *method_05;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_03;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_04;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_05;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_06;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		UnityEngine_ParticleSystem_o *pUVar8;
		UnityEngine_Transform_o *pUVar9;
		Il2CppClass *pIVar10;
		float fVar11;
		undefined8 uVar12;
		float fVar13;
		undefined8 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		float fVar21;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o arenaLocal;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Vector3_o worldPos;
		UnityEngine_Vector3_o arenaLocal_01;
		UnityEngine_Vector3_o arenaLocal_02;
		UnityEngine_Vector3_o worldPos_00;
		UnityEngine_Vector3_o worldPos_01;
		undefined1 auStack_c0 [48];
		undefined8 uStack_90;
		undefined8 uStack_88;
		UnityEngine_Vector3_o arenaLocal_00;

		pUVar1 = &this.landPos;
		fVar13 = this.height;
		uVar15 = pUVar1.x;
		uVar18 = pUVar1.y;
		uVar14 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
		UVar22.x = (float)uVar15 + (float)uVar14 * fVar13;
		fVar11 = (float)uVar18 + (float)((ulong)uVar14 >> 0x20) * fVar13;
		uVar14 = CONCAT44(fVar11,UVar22.x);
		fVar13 = (this.landPos).z + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * fVar13;
		uVar12 = 0;
		if (this.evAppear == false) {
			bVar6 = true;
			if (0.0 <= this.age) {
				pUVar8 = this.portalSparks;
				this.evAppear = true;
				uStack_88 = 0;
				UVar22.y = fVar11;
				UVar22.z = fVar13;
				uStack_90 = uVar14;
				UVar22 = Courtwork_FX_BurnoutFX.W(this,UVar22,p);
				if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				Courtwork_FX_BurnoutFX.Emit(pUVar8,0x1a,UVar22,method);
				bVar6 = false;
				bVar2 = true;
				p = extraout_x1_00;
				uVar14 = uStack_90;
				uVar12 = uStack_88;
			}
			else {
				bVar2 = false;
			}
		}
		else {
			bVar2 = false;
			bVar6 = true;
		}
		fVar11 = this.age;
		if (0.3 <= fVar11) {
			pUVar8 = this.flashPortal;
			uStack_90 = uVar14;
			uStack_88 = uVar12;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = UnityEngine_Object.op_Implicit(pUVar8);
			p = method_00;
			if ((bVar5) && (this.flashPortalFired == false)) {
				pUVar8 = this.flashPortal;
				this.flashPortalFired = true;
				uVar3 = (ulong)uStack_90 >> 0x20;
				UVar23.z = fVar13;
				UVar23.x = (float)(undefined4)uStack_90;
				UVar23.y = (float)uStack_90._4_4_;
				UVar22 = Courtwork_FX_BurnoutFX.W(this,UVar23,method_00);
				if ((bVar6) && (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				bVar2 = true;
				Courtwork_FX_BurnoutFX.Emit(pUVar8,1,UVar22,method);
				pUVar8 = this.portalSparks;
				UVar24.x = (undefined4)uStack_90;
				UVar24.y = (float)(int)uVar3;
				UVar24.z = fVar13;
				UVar22 = Courtwork_FX_BurnoutFX.W(this,UVar24,method_01);
				Courtwork_FX_BurnoutFX.Emit(pUVar8,0x12,UVar22,method);
				p = extraout_x1_01;
			}
		}
		pUVar4 = UnityEngine_Vector3_TypeInfo;
		if ((this.evImpact == false) && (0.95 <= this.age)) {
			uVar16 = pUVar1.x;
			uVar19 = pUVar1.y;
			this.evImpact = true;
			uVar14 = *(undefined8 *)&pUVar4.interfaceOffsets[1].offset;
			arenaLocal.x = (float)uVar16 + (float)uVar14 * 0.05;
			arenaLocal.z = (this.landPos).z + *(float *)&pUVar4.interfaceOffsets[2].interfaceType * 0.05;
			arenaLocal.y = (float)uVar19 + (float)((ulong)uVar14 >> 0x20) * 0.05;
			UVar22 = Courtwork_FX_BurnoutFX.W(this,arenaLocal,p);
			pUVar8 = this.flashImpact;
			if ((!bVar2) && (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar2 = true;
			Courtwork_FX_BurnoutFX.Emit(pUVar8,1,UVar22,method);
			pUVar8 = this.dust;
			uVar14 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			arenaLocal_00.x = (float)uVar14 * 0.6;
			arenaLocal_00.z = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.6;
			arenaLocal_00.y = (float)((ulong)uVar14 >> 0x20) * 0.6;
			UVar23 = Courtwork_FX_BurnoutFX.W(this,arenaLocal_00,method_02);
			UVar24 = Courtwork_FX_BurnoutFX.W(this,* UnityEngine_Vector3_TypeInfo.interfaceOffsets,method_03);
			worldPos.x = (UVar22.x + UVar23.x) - UVar24.x;
			worldPos.y = (UVar22.y + UVar23.y) - UVar24.y;
			worldPos.z = (UVar22.z + UVar23.z) - UVar24.z;
			Courtwork_FX_BurnoutFX.Emit(pUVar8,0x22,worldPos,method);
			Courtwork_FX_BurnoutFX.Emit(this.impactSparks,0x2c,UVar22,method);
			Courtwork_FX_BurnoutFX.Emit(this.rubberL,6,UVar22,method);
			p = extraout_x1_02;
		}
		pUVar4 = UnityEngine_Vector3_TypeInfo;
		if ((this.evBounce2 == false) && (1.48 <= this.age)) {
			uVar17 = pUVar1.x;
			uVar20 = pUVar1.y;
			this.evBounce2 = true;
			uVar14 = *(undefined8 *)&pUVar4.interfaceOffsets[1].offset;
			arenaLocal_01.x = (float)uVar17 + (float)uVar14 * 0.05;
			arenaLocal_01.z = (this.landPos).z + *(float *)&pUVar4.interfaceOffsets[2].interfaceType * 0.05;
			arenaLocal_01.y = (float)uVar20 + (float)((ulong)uVar14 >> 0x20) * 0.05;
			UVar22 = Courtwork_FX_BurnoutFX.W(this,arenaLocal_01,p);
			pUVar8 = this.dust;
			uVar14 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			arenaLocal_02.x = (float)uVar14 * 0.6;
			arenaLocal_02.y = (float)((ulong)uVar14 >> 0x20) * 0.6;
			arenaLocal_02.z = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.6;
			UVar23 = Courtwork_FX_BurnoutFX.W(this,arenaLocal_02,method_04);
			UVar24 = Courtwork_FX_BurnoutFX.W(this,* UnityEngine_Vector3_TypeInfo.interfaceOffsets,method_05);
			if ((!bVar2) && (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			worldPos_00.y = (UVar22.y + UVar23.y) - UVar24.y;
			worldPos_00.x = (UVar22.x + UVar23.x) - UVar24.x;
			worldPos_00.z = (UVar22.z + UVar23.z) - UVar24.z;
			Courtwork_FX_BurnoutFX.Emit(pUVar8,0xc,worldPos_00,method);
			Courtwork_FX_BurnoutFX.Emit(this.impactSparks,10,UVar22,method);
			bVar2 = true;
			p = extraout_x1_03;
		}
		if (((this.evBackfire1 == false) && (1.2 <= this.age)) && (this.age < this.exitAt)) {
			this.evBackfire1 = true;
			Courtwork_FX_BurnoutFX.BackFire(this,7,method);
			p = extraout_x1_04;
		}
		if (((this.evBackfire2 == false) && (1.37 <= this.age)) && (this.age < this.exitAt)) {
			this.evBackfire2 = true;
			Courtwork_FX_BurnoutFX.BackFire(this,7,method);
			p = extraout_x1_05;
		}
		if ((this.evExit == false) && (this.exitAt <= this.age)) {
			pUVar9 = this.carRoot;
			this.evExit = true;
			if ((fVar11 < 0.3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar6 = UnityEngine_Object.op_Implicit(pUVar9);
			if (bVar6) {
				pUVar9 = this.carRoot;
			}
			else {
				pUVar9 = UnityEngine_Component.get_transform(this);
			}
			UVar22 = UnityEngine_Transform.get_position(pUVar9);
			pUVar8 = this.launchSmoke;
			pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar11 = (float)pIVar7[1].offset;
			fVar13 = *(float *)&pIVar7[1].field_0xc;
			fVar21 = *(float *)&pIVar7[2].interfaceType;
			if ((!bVar2) && (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			worldPos_01.y = UVar22.y + fVar13 * 0.8;
			worldPos_01.x = UVar22.x + fVar11 * 0.8;
			worldPos_01.z = UVar22.z + fVar21 * 0.8;
			Courtwork_FX_BurnoutFX.Emit(pUVar8,0x1a,worldPos_01,method);
			Courtwork_FX_BurnoutFX.BackFire(this,10,method);
			bVar2 = true;
			p = extraout_x1_06;
		}
		if ((this.evGone != false) || (this.age < this.exitAt + 0.95)) {
			return;
		}
		this.evGone = true;
		UVar22 = Courtwork_FX_BurnoutFX.W(this,this.exitEndPos,p);
		pUVar8 = this.flashExit;
		if ((!bVar2) && (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		Courtwork_FX_BurnoutFX.Emit(pUVar8,1,UVar22,method);
		pUVar8 = this.exitSparks;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Implicit(pUVar8);
		if (!bVar6) {
			return;
		}
		if ((pUVar8 != null) && (pUVar9 = UnityEngine_Component.get_transform(pUVar8), pUVar9 != null)) {
			UnityEngine_Transform.set_position(pUVar9,UVar22);
			FUN_059990f8(pUVar8,0x2a);
			if (*(int *)&UnityEngine_ParticleSystem_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar10 = UnityEngine_ParticleSystem_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar10 != null) {
				func_0x05c33a50(auStack_c0,0,0x90);
				(*(code *)pIVar10.namespaze) (pIVar10.element_class,pUVar8,auStack_c0,0x2a,0, *(undefined8 *)&(pIVar10.byval_arg).bits);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private void BackFire(int n)
	{
		bool bVar1;
		UnityEngine_ParticleSystem_o *pUVar2;
		Il2CppClass *pIVar3;
		undefined1 auStack_c0 [144];

		pUVar2 = this.flameL;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(pUVar2);
		if (bVar1) {
			if (this.flameL == null) goto LAB_029c0a7c;
			UnityEngine_ParticleSystem.Emit(this.flameL,n);
		}
		bVar1 = UnityEngine_Object.op_Implicit(this.flameR);
		if (!bVar1) {
			return;
		}
		pUVar2 = this.flameR;
		if (pUVar2 != null) {
			FUN_059990f8(pUVar2,n);
			if (*(int *)&UnityEngine_ParticleSystem_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = UnityEngine_ParticleSystem_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar3 != null) {
				func_0x05c33a50(auStack_c0,0,0x90);
				(*(code *)pIVar3.namespaze) (pIVar3.element_class,pUVar2,auStack_c0,n,0, *(undefined8 *)&(pIVar3.byval_arg).bits);
			}
			return;
		}
		LAB_029c0a7c:
		ThrowNullReferenceException();
	}

	private static void SetRate(ParticleSystem ps, float perSecond)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_28;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(ps);
		if (bVar1) {
			UStack_28 = UnityEngine_ParticleSystem.get_emission(ps);
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&UStack_28,perSecond);
		}
		return;
	}

	private void SetAllRates(float v)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		UnityEngine_ParticleSystem_o *pUVar2;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_28;

		pUVar2 = this.smokeL;
		if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		Courtwork_FX_BurnoutFX.SetRate(pUVar2,v,method);
		Courtwork_FX_BurnoutFX.SetRate(this.smokeR,v,method_00);
		Courtwork_FX_BurnoutFX.SetRate(this.smokeBank,v,method_01);
		Courtwork_FX_BurnoutFX.SetRate(this.sparkL,v,method_02);
		Courtwork_FX_BurnoutFX.SetRate(this.sparkR,v,method_03);
		Courtwork_FX_BurnoutFX.SetRate(this.rubberL,v,method_04);
		Courtwork_FX_BurnoutFX.SetRate(this.rubberR,v,method_05);
		Courtwork_FX_BurnoutFX.SetRate(this.tailTrailL,v,method_06);
		Courtwork_FX_BurnoutFX.SetRate(this.tailTrailR,v,method_07);
		Courtwork_FX_BurnoutFX.SetRate(this.streaks,v,method_08);
		Courtwork_FX_BurnoutFX.SetRate(this.flameL,v,method_09);
		pUVar2 = this.flameR;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(pUVar2);
		if (bVar1) {
			UStack_28 = UnityEngine_ParticleSystem.get_emission(pUVar2);
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTimeMultiplier(&UStack_28,v);
		}
		return;
	}

	private void UpdateEmission(BurnoutFX.Pose p, Vector3 vel)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1;
		Courtwork_FX_BurnoutFX_Pose_o *extraout_x1_00;
		Courtwork_FX_BurnoutFX_Pose_o *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_10;
		MethodInfo *method_11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_ParticleSystem_o *exists;
		float fVar5;
		float fVar6;
		Il2CppClass *pIVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_90;
		UnityEngine_Vector3_o UStack_80;

		fVar12 = vel.z;
		fVar8 = vel.y;
		fVar5 = vel.x;
		method_00 = p;
		fVar15 = this.age;
		fVar13 = this.exitAt;
		if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		fVar13 = fVar13 + 0.95;
		fVar9 = (fVar15 + -1.2) / 0.35;
		fVar14 = 0.0;
		if ((0.0 <= fVar9) && (fVar14 = fVar9, 1.0 < fVar9)) {
			fVar14 = 1.0;
		}
		if (fVar13 <= fVar15) {
			fVar10 = this.age;
			fVar9 = 0.0;
		}
		else {
			fVar10 = this.age;
			fVar9 = 0.0;
			if (1.2 <= fVar10 && (p.grounded & 1U) != 0) {
				fVar9 = fVar14 * fVar14 * (3.0 - (fVar14 + fVar14));
			}
		}
		fVar10 = fVar10 - this.exitAt;
		fVar11 = p.speed * 0.25;
		fVar14 = 0.0;
		if (fVar10 <= 0.25) {
			fVar14 = fVar9;
		}
		fVar9 = 0.0;
		if ((0.0 <= fVar11) && (fVar9 = fVar11, 1.0 < fVar11)) {
			fVar9 = 1.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.smokeL,fVar14 * 18.0,method_00);
		Courtwork_FX_BurnoutFX.SetRate(this.smokeR,fVar14 * 18.0,method_01);
		fVar6 = fVar9 + 0.4;
		fVar11 = 0.0;
		if ((0.0 <= fVar6) && (fVar11 = fVar6, 1.0 < fVar6)) {
			fVar11 = 1.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.smokeBank,fVar14 * 4.5 * fVar11,method_02);
		fVar6 = p.slide / 20.0 + 0.25;
		fVar11 = 0.0;
		if ((0.0 <= fVar6) && (fVar11 = fVar6, 1.0 < fVar6)) {
			fVar11 = 1.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.sparkL,fVar14 * 24.0 * fVar11,method_03);
		fVar6 = p.slide / 20.0 + 0.25;
		fVar11 = 0.0;
		if ((0.0 <= fVar6) && (fVar11 = fVar6, 1.0 < fVar6)) {
			fVar11 = 1.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.sparkR,fVar14 * 24.0 * fVar11,method_04);
		fVar14 = fVar14 * 11.0 * fVar9;
		Courtwork_FX_BurnoutFX.SetRate(this.rubberL,fVar14,method_05);
		Courtwork_FX_BurnoutFX.SetRate(this.rubberR,fVar14,method_06);
		fVar14 = 0.0;
		if ((fVar15 < fVar13) && (1.2 <= this.age)) {
			fVar14 = 0.0;
			if ((p.visible & 1U) != 0) {
				fVar14 = fVar9 * 60.0;
			}
		}
		Courtwork_FX_BurnoutFX.SetRate(this.tailTrailL,fVar14,method_07);
		Courtwork_FX_BurnoutFX.SetRate(this.tailTrailR,fVar14,method_08);
		fVar14 = 90.0;
		fVar9 = this.age;
		bVar1 = false;
		if ((0.18 < fVar10) && (bVar1 = false, !NAN(fVar15) && !NAN(fVar13))) {
			bVar1 = fVar15 < fVar13;
		}
		if (!bVar1) {
			fVar14 = 0.0;
		}
		bVar1 = true;
		bVar2 = false;
		if (fVar9 < 0.95) {
			bVar1 = false;
			bVar2 = true;
			if (!NAN(fVar9)) {
				bVar1 = fVar9 < 0.34;
				bVar2 = false;
			}
		}
		if (bVar1 == bVar2) {
			fVar14 = 75.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.streaks,fVar14,method_09);
		exists = this.streaks;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		method_10 = extraout_x1_01;
		if ((bVar1) && (fVar13 = fVar12 * fVar12 + fVar5 * fVar5 + fVar8 * fVar8, 1.0 < fVar13)) {
			if (this.streaks != null) {
				__this_00 = UnityEngine_Component.get_transform(this.streaks);
				if (this.carRoot != null) {
					UVar16 = UnityEngine_Transform.get_position(this.carRoot);
					pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					fVar15 = (float)pIVar4[1].offset;
					fVar14 = *(float *)&pIVar4[1].field_0xc;
					fVar9 = *(float *)&pIVar4[2].interfaceType;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar13 = SQRT(fVar13);
					if (fVar13 <= 1e-05) {
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						pIVar7 = pIVar4.interfaceType;
						fVar12 = (float)pIVar4.offset;
					}
					else {
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						pIVar7 = CONCAT44(fVar8 / fVar13,fVar5 / fVar13);
						fVar12 = fVar12 / fVar13;
					}
					UStack_80.x = -SUB84(pIVar7,0);
					UStack_80.y = -(float)((ulong)pIVar7 >> 0x20);
					UStack_80.z = -fVar12;
					UStack_90.x = (float)pIVar4[1].offset;
					UStack_90.y = *(float *)&pIVar4[1].field_0xc;
					UStack_90.z = *(float *)&pIVar4[2].interfaceType;
					rotation = UnityEngine_Quaternion.Internal_LookRotation(&UStack_80,&UStack_90);
					if (__this_00 != null) {
						position.x = UVar16.x + fVar15 * 0.5;
						position.y = UVar16.y + fVar14 * 0.5;
						position.z = UVar16.z + fVar9 * 0.5;
						UnityEngine_Transform.SetPositionAndRotation(__this_00,position,rotation);
						method_10 = extraout_x1_02;
						goto LAB_029beea0;
					}
				}
			}
			ThrowNullReferenceException();
		}
		LAB_029beea0:
		fVar5 = 95.0;
		bVar1 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar10 < 0.55) {
			bVar1 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar10)) {
				bVar1 = fVar10 < 0.0;
				bVar2 = fVar10 == 0.0;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar1 != bVar3) {
			fVar5 = 0.0;
		}
		Courtwork_FX_BurnoutFX.SetRate(this.flameL,fVar5,method_10);
		Courtwork_FX_BurnoutFX.SetRate(this.flameR,fVar5,method_11);
		return;
	}

	private void SetFade(Renderer r, float fade, float opacityScale = 1)
	{
		bool bVar1;
		UnityEngine_MaterialPropertyBlock_o *pUVar2;
		long lVar3;
		longlong lVar4;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Implicit(r);
		if (!bVar1) {
			return;
		}
		if (r != null) {
			UnityEngine_Renderer.set_enabled(r,0.003 < fade);
			if (fade <= 0.003) {
				return;
			}
			pUVar2 = this.block;
			if (pUVar2 == null) {
				pUVar2 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
				UnityEngine_MaterialPropertyBlock.ctor(pUVar2);
				this.block = pUVar2;
				func_0x02614f88(&this.block,pUVar2);
				pUVar2 = this.block;
			}
			UnityEngine_Renderer.GetPropertyBlock(r,pUVar2);
			pUVar2 = this.block;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar2 != null) {
				UnityEngine_MaterialPropertyBlock.SetFloat(pUVar2,Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[1].offset, fade * opacityScale);
				pUVar2 = this.block;
				if (r == null) {
					ThrowNullReferenceException(0,pUVar2,0);
				}
				lVar3 = r.m_CachedPtr;
				if (lVar3 != 0) {
					lVar4 = 0;
					if (pUVar2 != null) {
						lVar4 = pUVar2.m_Ptr;
					}
					if (pcRam00000000063b8c98 == (code *)0x0) {
						pcRam00000000063b8c98 = (code *)func_0x02614fa0(&UNK_01131bf5 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
					}
					(*pcRam00000000063b8c98)(lVar3,lVar4);
					return;
				}
				FUN_05931ee8(r,0);
			}
		}
		ThrowNullReferenceException();
	}

	private static void Place(Transform t, Vector3 localPos, Quaternion localRot, float scaleXY)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		long lVar2;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(t);
		if (!bVar1) {
			return;
		}
		UnityEngine_Transform.set_localPosition(t,localPos);
		UnityEngine_Transform.set_localRotation(t,localRot);
		if (t != null) {
			lVar2 = t.m_CachedPtr;
			if (lVar2 == 0) {
				FUN_05931ee8(t,0);
			}
			if (pcRam00000000063ba338 == (code *)0x0) {
				pcRam00000000063ba338 = (code *)func_0x02614fa0(&UNK_011b1209 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
			}
			(*pcRam00000000063ba338)(lVar2,&stack0xffffffffffffffd4);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private void ApplyVisuals(BurnoutFX.Pose p)
	{
		UnityEngine_Vector3_o *pUVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		UnityEngine_MaterialPropertyBlock_o *pUVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_07;
		MethodInfo *extraout_x1_08;
		MethodInfo *method_04;
		MethodInfo *pMVar6;
		ulong uVar7;
		UnityEngine_ParticleSystem_array *pUVar8;
		System_Int32_array *pSVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		UnityEngine_Object_o *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Renderer_o *pUVar13;
		int iVar14;
		long lVar15;
		ulong uVar16;
		UnityEngine_Renderer_array *pUVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		undefined4 uVar31;
		float fVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		undefined4 uVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		float fVar38;
		float fVar39;
		float fVar40;
		float fVar41;
		undefined8 uVar42;
		float fVar43;
		undefined4 uVar44;
		float fVar45;
		undefined4 uVar46;
		UnityEngine_Vector3_o UVar47;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o localPos_00;
		UnityEngine_Vector3_o localPos_01;
		UnityEngine_Vector3_o localPos_02;
		UnityEngine_Vector3_o localPos_03;
		UnityEngine_Color_o value_01;
		UnityEngine_Quaternion_o UVar48;
		UnityEngine_Quaternion_o UVar49;
		UnityEngine_Quaternion_o localRot;
		float fStack_cc;
		float fStack_c0;
		UnityEngine_Vector3_o UStack_bc;
		UnityEngine_Vector3_o UStack_b0;

		fVar18 = this.exitAt;
		fVar40 = this.age;
		if (this.phase == 1) {
			fVar26 = 1.0;
		LAB_029bf38c:
			fVar41 = fVar40;
			fVar19 = fVar40;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar41 = this.age;
			}
		}
		else {
			if (this.phase == 3) {
				fVar26 = 0.0;
				goto LAB_029bf38c;
			}
			fVar26 = this.fadeClock;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar26 = fVar26 / 1.5749999;
			fVar41 = 0.0;
			if ((0.0 <= fVar26) && (fVar41 = fVar26, 1.0 < fVar26)) {
				fVar41 = 1.0;
			}
			fVar26 = 1.0 - fVar41 * fVar41 * (3.0 - (fVar41 + fVar41));
			fVar41 = this.age;
			fVar19 = this.age;
		}
		fVar21 = 1.0;
		if (fVar18 + 0.95 <= fVar19) {
			fVar21 = 0.0;
		}
		fStack_c0 = 0.0;
		fVar19 = (fVar41 + -1.2) / 0.3;
		fVar18 = 0.0;
		if ((0.0 <= fVar19) && (fVar18 = fVar19, 1.0 < fVar19)) {
			fVar18 = 1.0;
		}
		fVar40 = fVar40 + -0.95;
		if (0.3 <= fVar41) {
			fVar19 = (float)func_0x05c33a20((fVar41 + -0.3) * -11.0);
			fStack_c0 = fVar19 * 0.9 + 0.0;
		}
		if (0.0 <= fVar40) {
			fVar19 = (float)func_0x05c33a20(fVar40 * -9.0);
			fStack_c0 = fVar19 * 0.7 + fStack_c0;
		}
		fVar41 = fVar41 - this.exitAt;
		if (0.65 < fVar41) {
			fVar20 = (fVar41 + -0.65) / 0.3;
			fVar19 = 0.0;
			if ((0.0 <= fVar20) && (fVar19 = fVar20, 1.0 < fVar20)) {
				fVar19 = 1.0;
			}
			fStack_c0 = fStack_c0 + fVar19 * fVar19 * (3.0 - (fVar19 + fVar19)) * 1.2;
		}
		if (this.block == null) {
			pUVar5 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(pUVar5);
			this.block = pUVar5;
			func_0x02614f88(&this.block,pUVar5);
		}
		pUVar17 = this.carRenderers;
		if (pUVar17 != null) {
			iVar14 = (int)pUVar17.Length;
			fVar21 = fVar21 * fVar18 * fVar18 * (3.0 - (fVar18 + fVar18));
			fStack_cc = 0.45;
			if (0 < iVar14) {
				bVar4 = false;
				uVar16 = 0;
				uVar7 = pUVar17.Length & 0xffffffff;
				do {
					if (uVar7 <= uVar16) goto LAB_029c0774;
					pUVar11 = pUVar17[uVar16];
					if (!bVar4) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar4 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(pUVar11);
					if (bVar3) {
						if (pUVar11 == null) goto LAB_029c03f4;
						UnityEngine_Renderer.GetPropertyBlock(pUVar11,this.block);
						if (this.block == null) goto LAB_029c03f4;
						value_01.g = fStack_c0 * 0.55;
						value_01.r = fStack_c0;
						value_01.a = fStack_c0 * 0.0;
						value_01.b = fStack_c0 * 0.45;
						UnityEngine_MaterialPropertyBlock.SetColor(this.block, *(int *)&Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[1].field_0xc, value_01);
						pUVar5 = this.block;
						if (pUVar5 == null) goto LAB_029c03f4;
						fVar18 = (float)func_0x05c33a30(this.age * 14.0);
						UnityEngine_MaterialPropertyBlock.SetFloat(pUVar5,*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[2]. interfaceType,fVar21 * 2.6 * (fVar18 * 0.15 + 0.85) + 0.35);
						if (this.block == null) goto LAB_029c03f4;
						UnityEngine_MaterialPropertyBlock.SetFloat(this.block, *(int *)((long)&Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[2]. interfaceType + 4),fVar21 * 0.4 + 0.22);
						method = 0x0;
						UnityEngine_Renderer.SetPropertyBlock(pUVar11,this.block);
					}
					uVar2 = (uint)pUVar17.Length;
					uVar7 = (ulong)uVar2;
					uVar16 = uVar16 + 1;
				} while ((long)uVar16 < (long)(int)uVar2);
			}
			fVar19 = this.age;
			fVar20 = fVar19 / 0.38;
			fVar18 = 0.0;
			if ((0.0 <= fVar20) && (fVar18 = fVar20, 1.0 < fVar20)) {
				fVar18 = 1.0;
			}
			fVar22 = (fVar19 + -1.15) / 0.35;
			fVar20 = 0.0;
			if ((0.0 <= fVar22) && (fVar20 = fVar22, 1.0 < fVar22)) {
				fVar20 = 1.0;
			}
			fVar23 = fVar19 / 0.12;
			fVar22 = 0.0;
			if ((0.0 <= fVar23) && (fVar22 = fVar23, 1.0 < fVar23)) {
				fVar22 = 1.0;
			}
			pUVar1 = &this.landPos;
			fVar23 = (fVar19 + -1.25) / 0.3;
			fVar19 = 0.0;
			if ((0.0 <= fVar23) && (fVar19 = fVar23, 1.0 < fVar23)) {
				fVar19 = 1.0;
			}
			fVar24 = this.height;
			fVar38 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
			uVar42 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
			fVar43 = (this.landPos).z;
			uVar44 = pUVar1.x;
			uVar46 = pUVar1.y;
			UStack_b0.x = 1.5707964;
			UStack_b0.y = 0.0;
			UStack_b0.z = 0.0;
			UVar48 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
			fVar27 = UVar48.w;
			fVar25 = UVar48.z;
			fVar45 = UVar48.y;
			fVar23 = UVar48.x;
			pUVar11 = this.portalRing;
			if ((iVar14 < 1) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Implicit(pUVar11);
			pUVar12 = 0x0;
			if (bVar4) {
				if (this.portalRing == null) goto LAB_029c03f4;
				pUVar12 = UnityEngine_Component.get_transform(this.portalRing);
			}
			fVar18 = fVar18 + -1.0;
			UStack_b0.x = 0.0;
			UStack_b0.y = 0.0;
			fVar43 = fVar43 + fVar38 * fVar24;
			fVar38 = (float)uVar44 + (float)uVar42 * fVar24;
			fVar32 = (float)uVar46 + (float)((ulong)uVar42 >> 0x20) * fVar24;
			UVar47.y = fVar32;
			UVar47.x = fVar38;
			fVar39 = (fVar18 * fVar18 * 1.70158 + fVar18 * fVar18 * fVar18 * 2.70158 + 1.0) * (1.0 - fVar20 * fVar20 * (3.0 - (fVar20 + fVar20)));
			fVar22 = fVar22 * (1.0 - fVar19 * fVar19 * (3.0 - (fVar19 + fVar19)));
			UStack_b0.z = this.age * 150.0 * 0.017453292;
			UVar49 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
			fVar28 = UVar49.w;
			fVar24 = UVar49.z;
			fVar20 = UVar49.y;
			fVar19 = UVar49.x;
			fVar18 = 0.0;
			if (0.0 <= fVar39) {
				fVar18 = fVar39;
			}
			UVar49.x = (fVar45 * fVar24 + fVar27 * fVar19 + fVar23 * fVar28) - fVar25 * fVar20;
			UVar49.y = (fVar25 * fVar19 + fVar27 * fVar20 + fVar45 * fVar28) - fVar23 * fVar24;
			UVar49.z = (fVar23 * fVar20 + fVar27 * fVar24 + fVar25 * fVar28) - fVar45 * fVar19;
			UVar49.w = ((fVar27 * fVar28 - fVar23 * fVar19) - fVar45 * fVar20) - fVar25 * fVar24;
			UVar47.z = fVar43;
			Courtwork_FX_BurnoutFX.Place(pUVar12,UVar47,UVar49,fVar18 * 4.8,method_00);
			Courtwork_FX_BurnoutFX.SetFade(this,this.portalRing,fVar22 * 1.5,1.0,method);
			bVar4 = UnityEngine_Object.op_Implicit(this.portalHalo);
			pUVar12 = 0x0;
			pMVar6 = extraout_x1;
			if (bVar4) {
				if (this.portalHalo == null) goto LAB_029c03f4;
				pUVar12 = UnityEngine_Component.get_transform(this.portalHalo);
				pMVar6 = extraout_x1_00;
			}
			uVar42 = *(undefined8 *) ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
			localPos.x = fVar38 + (float)uVar42 * 0.05;
			localPos.z = fVar43 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].field_0xc * 0.05;
			localPos.y = fVar32 + (float)((ulong)uVar42 >> 0x20) * 0.05;
			Courtwork_FX_BurnoutFX.Place(pUVar12,localPos,UVar48,fVar18 * 8.5,pMVar6);
			Courtwork_FX_BurnoutFX.SetFade(this,this.portalHalo,fVar22 * 0.9,1.0,method);
			fVar19 = (this.age + -0.05) * 4.0;
			fVar18 = 0.0;
			if ((0.0 <= fVar19) && (fVar18 = fVar19, 1.0 < fVar19)) {
				fVar18 = 1.0;
			}
			fVar20 = fVar40 + 0.02 + fVar40 + 0.02;
			fVar19 = 0.0;
			if ((0.0 <= fVar20) && (fVar19 = fVar20, 1.0 < fVar20)) {
				fVar19 = 1.0;
			}
			pUVar17 = this.beams;
			if (pUVar17 != null) {
				lVar15 = 4;
				fVar20 = fVar18 * fVar18 * (3.0 - (fVar18 + fVar18));
				fVar18 = 1.0 - fVar19 * fVar19 * (3.0 - (fVar19 + fVar19));
				fVar19 = fVar20 * fVar18;
				do {
					uVar2 = (uint)pUVar17.Length;
					uVar16 = lVar15 - 4;
					if ((long)(int)uVar2 <= (long)uVar16) {
						fVar19 = 0.0;
						if (0.0 <= fVar40) {
							fVar19 = (float)func_0x05c33a20(fVar40 * -2.4);
							fVar19 = fVar19 * 1.4;
						}
						bVar4 = UnityEngine_Object.op_Implicit(this.floorFlare);
						pUVar12 = 0x0;
						pMVar6 = extraout_x1_01;
						if (bVar4) {
							if (this.floorFlare == null) break;
							pUVar12 = UnityEngine_Component.get_transform(this.floorFlare);
							pMVar6 = extraout_x1_02;
						}
						uVar42 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
						uVar36 = pUVar1.x;
						uVar37 = pUVar1.y;
						localPos_00.x = (float)uVar36 + (float)uVar42 * 0.03;
						localPos_00.z = (this.landPos).z + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.03;
						fVar22 = 0.0;
						if (0.0 <= fVar40) {
							fVar24 = fVar40 + fVar40;
							if ((0.0 <= fVar24) && (fVar22 = fVar24, 1.0 < fVar24)) {
								fVar22 = 1.0;
							}
							fVar22 = 1.0 - fVar22;
							fVar22 = 1.0 - fVar22 * fVar22 * fVar22;
							fVar22 = fVar22 + fVar22;
						}
						localPos_00.y = (float)uVar37 + (float)((ulong)uVar42 >> 0x20) * 0.03;
						Courtwork_FX_BurnoutFX.Place(pUVar12,localPos_00,UVar48,fVar22 + 6.5,pMVar6);
						Courtwork_FX_BurnoutFX.SetFade(this,this.floorFlare,fVar26 * (fVar20 * 0.45 * fVar18 + fVar19),1.0,method);
						fVar19 = fVar40 / 0.55;
						fVar18 = 0.0;
						if ((0.0 <= fVar19) && (fVar18 = fVar19, 1.0 < fVar19)) {
							fVar18 = 1.0;
						}
						bVar4 = UnityEngine_Object.op_Implicit(this.shock);
						pUVar12 = 0x0;
						pMVar6 = extraout_x1_03;
						if (bVar4) {
							if (this.shock == null) break;
							pUVar12 = UnityEngine_Component.get_transform(this.shock);
							pMVar6 = extraout_x1_04;
						}
						uVar42 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
						uVar29 = pUVar1.x;
						uVar33 = pUVar1.y;
						localPos_01.x = (float)uVar29 + (float)uVar42 * 0.04;
						localPos_01.z = (this.landPos).z + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.04;
						if (fVar40 < 0.0) {
							fVar18 = 0.01;
						}
						else {
							fVar19 = 0.0;
							if ((0.0 <= fVar18) && (fVar19 = fVar18, 1.0 < fVar18)) {
								fVar19 = 1.0;
							}
							fVar19 = 1.0 - fVar19;
							fVar18 = (1.0 - fVar19 * fVar19 * fVar19) * 17.0 + 1.5;
						}
						localPos_01.y = (float)uVar33 + (float)((ulong)uVar42 >> 0x20) * 0.04;
						Courtwork_FX_BurnoutFX.Place(pUVar12,localPos_01,UVar48,fVar18,pMVar6);
						fVar18 = 0.0;
						if (0.0 <= fVar40) {
							fVar19 = fVar40 / 0.6;
							fVar18 = 0.0;
							if ((0.0 <= fVar19) && (fVar18 = fVar19, 1.0 < fVar19)) {
								fVar18 = 1.0;
							}
							fVar18 = (1.0 - fVar18 * fVar18 * (3.0 - (fVar18 + fVar18))) * 1.3;
						}
						Courtwork_FX_BurnoutFX.SetFade(this,this.shock,fVar18,1.0,method);
						fVar18 = this.age;
						bVar4 = UnityEngine_Object.op_Implicit(this.shock2);
						pUVar12 = 0x0;
						pMVar6 = extraout_x1_05;
						if (bVar4) {
							if (this.shock2 == null) break;
							pUVar12 = UnityEngine_Component.get_transform(this.shock2);
							pMVar6 = extraout_x1_06;
						}
						uVar42 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
						fVar18 = fVar18 + -1.48;
						uVar30 = pUVar1.x;
						uVar34 = pUVar1.y;
						localPos_02.x = (float)uVar30 + (float)uVar42 * 0.045;
						localPos_02.z = (this.landPos).z + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.045;
						if (fVar18 < 0.0) {
							fVar19 = 0.01;
						}
						else {
							fVar20 = fVar18 / 0.45;
							fVar19 = 0.0;
							if ((0.0 <= fVar20) && (fVar19 = fVar20, 1.0 < fVar20)) {
								fVar19 = 1.0;
							}
							fVar19 = 1.0 - fVar19;
							fVar19 = (1.0 - fVar19 * fVar19 * fVar19) * 8.0 + 1.0;
						}
						localPos_02.y = (float)uVar34 + (float)((ulong)uVar42 >> 0x20) * 0.045;
						Courtwork_FX_BurnoutFX.Place(pUVar12,localPos_02,UVar48,fVar19,pMVar6);
						fVar19 = 0.0;
						if (0.0 <= fVar18) {
							fVar18 = fVar18 / 0.45;
							fVar19 = 0.0;
							if ((0.0 <= fVar18) && (fVar19 = fVar18, 1.0 < fVar18)) {
								fVar19 = 1.0;
							}
							fVar19 = (1.0 - fVar19 * fVar19 * (3.0 - (fVar19 + fVar19))) * 0.7;
						}
						Courtwork_FX_BurnoutFX.SetFade(this,this.shock2,fVar19,1.0,method);
						bVar4 = UnityEngine_Object.op_Implicit(this.scorch);
						pUVar12 = 0x0;
						if (bVar4) {
							if (this.scorch == null) break;
							pUVar12 = UnityEngine_Component.get_transform(this.scorch);
						}
						uVar31 = pUVar1.x;
						uVar35 = pUVar1.y;
						UStack_b0.x = 0.0;
						UStack_b0.y = 0.0;
						uVar42 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
						fVar19 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
						fVar22 = (this.landPos).z;
						UStack_b0.z = 0.61086524;
						localPos_03.x = (float)uVar31 + (float)uVar42 * 0.02;
						localPos_03.y = (float)uVar35 + (float)((ulong)uVar42 >> 0x20) * 0.02;
						UVar48 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
						fVar38 = UVar48.w;
						fVar24 = UVar48.z;
						fVar20 = UVar48.y;
						fVar18 = UVar48.x;
						UVar48.x = (fVar45 * fVar24 + fVar27 * fVar18 + fVar23 * fVar38) - fVar25 * fVar20;
						UVar48.y = (fVar25 * fVar18 + fVar27 * fVar20 + fVar45 * fVar38) - fVar23 * fVar24;
						UVar48.z = (fVar23 * fVar20 + fVar27 * fVar24 + fVar25 * fVar38) - fVar45 * fVar18;
						UVar48.w = ((fVar27 * fVar38 - fVar23 * fVar18) - fVar45 * fVar20) - fVar25 * fVar24;
						localPos_03.z = fVar22 + fVar19 * 0.02;
						Courtwork_FX_BurnoutFX.Place(pUVar12,localPos_03,UVar48,6.2,method_01);
						fVar18 = 0.0;
						if (0.0 <= fVar40) {
							fVar40 = fVar40 / 0.12;
							fVar18 = 0.0;
							if ((0.0 <= fVar40) && (fVar18 = fVar40, 1.0 < fVar40)) {
								fVar18 = 1.0;
							}
							fVar18 = fVar26 * fVar18 * fVar18 * (3.0 - (fVar18 + fVar18));
						}
						Courtwork_FX_BurnoutFX.SetFade(this,this.scorch,fVar18,1.0,method);
						pUVar13 = this.skidRenderer;
						fVar18 = Courtwork_FX_BurnoutFX.SkidFade(this,method_02);
						Courtwork_FX_BurnoutFX.SetFade(this,pUVar13,fVar18,1.0,method);
						fVar18 = 0.0;
						if ((p.visible & 1U) != 0) {
							fVar18 = 1.0;
						}
						fVar21 = fVar21 * fVar18;
						fVar18 = (float)func_0x05c33a30(this.age * 9.0);
						fVar40 = p.scale * 1.2;
						fVar18 = fVar18 * 0.15 + 0.85;
						if ((p.grounded & 1U) != 0) {
							fStack_cc = 1.0;
						}
						fVar26 = 0.0;
						if ((0.0 <= fVar40) && (fVar26 = fVar40, 1.0 < fVar40)) {
							fVar26 = 1.0;
						}
						Courtwork_FX_BurnoutFX.SetFade(this,this.underglow,fVar21 * fVar18 * fStack_cc * fVar26,1.0,method);
						pUVar8 = this.pins;
						if (pUVar8 != null) {
							uVar16 = 0;
							goto LAB_029c030c;
						}
						break;
					}
					if (uVar2 <= uVar16) goto LAB_029c0774;
					bVar4 = UnityEngine_Object.op_Implicit(pUVar17[lVar15 + -4]);
					if (bVar4) {
						pUVar17 = this.beams;
						if (pUVar17 == null) break;
						if ((uint)pUVar17.Length <= uVar16) goto LAB_029c0774;
						if ((pUVar17[lVar15 + -4] == null) || (pUVar12 = UnityEngine_Component.get_transform(pUVar17[lVar15 + -4]), pUVar12 == null)) break;
						value.z = (this.landPos).z;
						value.y = this.height * 0.5;
						value.x = (this.landPos).x;
						UnityEngine_Transform.set_localPosition(pUVar12,value);
						pUVar17 = this.beams;
						if (pUVar17 == null) break;
						if ((uint)pUVar17.Length <= uVar16) goto LAB_029c0774;
						if (pUVar17[lVar15 + -4] == null) break;
						pUVar12 = UnityEngine_Component.get_transform(pUVar17[lVar15 + -4]);
						UStack_b0.z = 0.0;
						UStack_b0._0_8_ = (ulong)(uint)((float)((int)lVar15 + -4) * 90.0 * 0.017453292) << 0x20;
						UVar49 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
						if (pUVar12 == null) break;
						UnityEngine_Transform.set_localRotation(pUVar12,UVar49);
						pUVar17 = this.beams;
						if (pUVar17 == null) break;
						if ((uint)pUVar17.Length <= uVar16) goto LAB_029c0774;
						if ((pUVar17[lVar15 + -4] == null) || (pUVar12 = UnityEngine_Component.get_transform(pUVar17[lVar15 + -4]), pUVar12 == null)) break;
						value_00.y = this.height;
						value_00.x = (fVar19 * 0.55 + 0.45) * 2.8;
						value_00.z = 1.0;
						UnityEngine_Transform.set_localScale(pUVar12,value_00);
						pUVar17 = this.beams;
						if (pUVar17 == null) break;
						if ((uint)pUVar17.Length <= uVar16) goto LAB_029c0774;
						Courtwork_FX_BurnoutFX.SetFade(this,pUVar17[lVar15 + -4],fVar19 * 0.9,1.0,method);
					}
					pUVar17 = this.beams;
					lVar15 = lVar15 + 1;
				} while (pUVar17 != null);
			}
		}
		LAB_029c03f4:
		ThrowNullReferenceException();
		LAB_029c030c:
		do {
			uVar2 = (uint)pUVar8.Length;
			if ((long)(int)uVar2 <= (long)uVar16) {
				fVar40 = (fVar41 + -0.2) / 0.4;
				fVar18 = 0.0;
				if ((0.0 <= fVar40) && (fVar18 = fVar40, 1.0 < fVar40)) {
					fVar18 = 1.0;
				}
				fVar26 = (fVar41 + -0.95 + -0.1) / 0.4;
				fVar40 = 0.0;
				if ((0.0 <= fVar26) && (fVar40 = fVar26, 1.0 < fVar26)) {
					fVar40 = 1.0;
				}
				fVar19 = (fVar41 + -0.2) / 0.1;
				fVar26 = 0.0;
				if ((0.0 <= fVar19) && (fVar26 = fVar19, 1.0 < fVar19)) {
					fVar26 = 1.0;
				}
				fVar19 = (fVar41 + -0.95 + -0.15) / 0.35;
				fVar41 = 0.0;
				if ((0.0 <= fVar19) && (fVar41 = fVar19, 1.0 < fVar19)) {
					fVar41 = 1.0;
				}
				fVar19 = (this.exitDir).x;
				fVar21 = (this.exitDir).y;
				fVar23 = (this.exitDir).z;
				pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				pMVar6 = 0x0;
				fVar24 = fVar23 - (float)pIVar10.offset;
				fVar22 = fVar21 - *(float *)((long)&pIVar10.interfaceType + 4);
				fVar20 = fVar19 - *(float *)&pIVar10.interfaceType;
				UStack_bc.z = *(float *)&pIVar10[2].interfaceType;
				UStack_bc.x = (float)pIVar10[1].offset;
				UStack_bc.y = *(float *)&pIVar10[1].field_0xc;
				UStack_b0.z = UStack_bc.z;
				UStack_b0.y = UStack_bc.y;
				UStack_b0.x = UStack_bc.x;
				if (9.9999994e-11 <= fVar24 * fVar24 + fVar20 * fVar20 + fVar22 * fVar22) {
					UStack_b0.z = fVar23;
					UStack_b0.y = fVar21;
					UStack_b0.x = fVar19;
				}
				UVar48 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_b0,&UStack_bc);
				fVar22 = UVar48.w;
				fVar20 = UVar48.z;
				fVar21 = UVar48.y;
				fVar19 = UVar48.x;
				bVar4 = UnityEngine_Object.op_Implicit(this.exitRing);
				pUVar12 = 0x0;
				if (bVar4) {
					if (this.exitRing == null) break;
					pUVar12 = UnityEngine_Component.get_transform(this.exitRing);
				}
				fVar18 = fVar18 + -1.0;
				UStack_b0.x = 0.0;
				UStack_b0.y = 0.0;
				UStack_b0.z = this.age * -170.0 * 0.017453292;
				fVar45 = (fVar18 * fVar18 * 1.70158 + fVar18 * fVar18 * fVar18 * 2.70158 + 1.0) * (1.0 - fVar40 * fVar40 * (3.0 - (fVar40 + fVar40)));
				fVar26 = fVar26 * (1.0 - fVar41 * fVar41 * (3.0 - (fVar41 + fVar41)));
				UVar47 = this.exitEndPos;
				UVar49 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
				fVar24 = UVar49.w;
				fVar23 = UVar49.z;
				fVar41 = UVar49.y;
				fVar40 = UVar49.x;
				fVar18 = 0.0;
				if (0.0 <= fVar45) {
					fVar18 = fVar45;
				}
				localRot.x = (fVar21 * fVar23 + fVar22 * fVar40 + fVar19 * fVar24) - fVar20 * fVar41;
				localRot.y = (fVar20 * fVar40 + fVar22 * fVar41 + fVar21 * fVar24) - fVar19 * fVar23;
				localRot.z = (fVar19 * fVar41 + fVar22 * fVar23 + fVar20 * fVar24) - fVar21 * fVar40;
				localRot.w = ((fVar22 * fVar24 - fVar19 * fVar40) - fVar21 * fVar41) - fVar20 * fVar23;
				Courtwork_FX_BurnoutFX.Place(pUVar12,UVar47,localRot,fVar18 * 4.2,method_03);
				Courtwork_FX_BurnoutFX.SetFade(this,this.exitRing,fVar26 * 1.5,1.0,pMVar6);
				bVar4 = UnityEngine_Object.op_Implicit(this.exitHalo);
				pUVar12 = 0x0;
				method_04 = extraout_x1_07;
				if (bVar4) {
					if (this.exitHalo == null) break;
					pUVar12 = UnityEngine_Component.get_transform(this.exitHalo);
					method_04 = extraout_x1_08;
				}
				Courtwork_FX_BurnoutFX.Place(pUVar12,this.exitEndPos,UVar48,fVar18 * 7.5,method_04);
				Courtwork_FX_BurnoutFX.SetFade(this,this.exitHalo,fVar26 * 0.9,1.0,pMVar6);
				return;
			}
			if (uVar2 <= uVar16) goto LAB_029c0774;
			bVar4 = UnityEngine_Object.op_Implicit(pUVar8[uVar16]);
			if (bVar4) {
				pUVar8 = this.pins;
				if (pUVar8 == null) break;
				if ((uint)pUVar8.Length <= uVar16) {
		LAB_029c0774:
					ThrowIndexOutOfRangeException();
				}
				if (pUVar8[uVar16] == null) break;
				pUVar13 =  UnityEngine_Component.GetComponent<__Canon>(pUVar8[uVar16],  Method_UnityEngine_Component_GetComponent<ParticleSystemRenderer>__);
				pSVar9 = this.pinKinds;
				if (pSVar9 == null) break;
				if ((uint)pSVar9.Length <= uVar16) goto LAB_029c0774;
				fVar40 = fStack_c0 * 0.6 + fVar21 * 1.5 * fVar18;
				if (pSVar9[uVar16] != 0) {
					fVar40 = fStack_c0 * 0.5 + fVar21;
				}
				if (pUVar13 == null) break;
				UnityEngine_Renderer.GetPropertyBlock(pUVar13,this.block);
				fVar19 = p.scale;
				fVar26 = 0.0;
				if ((0.0 <= fVar19) && (fVar26 = fVar19, 1.0 < fVar19)) {
					fVar26 = 1.0;
				}
				if (this.block == null) break;
				UnityEngine_MaterialPropertyBlock.SetFloat(this.block,Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[1].offset, fVar40 * fVar26);
				UnityEngine_Renderer.SetPropertyBlock(pUVar13,this.block);
			}
			pUVar8 = this.pins;
			uVar16 = uVar16 + 1;
		} while (pUVar8 != null);
		goto LAB_029c03f4;
	}

	private static float alive01(bool b)
	{
		float fVar1;

		fVar1 = 1.0;
		if (!b) {
			fVar1 = 0.0;
		}
		return fVar1;
	}

	public bool get_IsPlaying()
	{
		return this.phase - 1U < 2;
	}

	public bool get_IsFinished()
	{
		return this.phase == 3;
	}

	public float get_Age()
	{
		return this.age;
	}

	public bool get_Ending()
	{
		if (this.phase == 0) {
			return false;
		}
		if (this.collapsed != false) {
			return true;
		}
		return this.exitAt <= this.age;
	}

	public static BurnoutFX Spawn(BurnoutFX prefab, Vector3 rimCenter, Quaternion facing, float scale = 1)
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		Courtwork_FX_BurnoutFX_o *__this_00;
		float fVar3;
		UnityEngine_Vector3_o value;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		method_00 = 0x0;
		bVar1 = UnityEngine_Object.op_Equality(prefab,null);
		if (bVar1) {
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Debug.LogError("BurnoutFX.Spawn: no prefab given.");
			__this_00 = 0x0;
		}
		else {
			__this_00 =  UnityEngine_Object.Instantiate<__Canon>(prefab,rimCenter,facing, Method_UnityEngine_Object_Instantiate<BurnoutFX>__);
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar3 = 0.01;
			if (0.01 <= scale) {
				fVar3 = scale;
			}
			value.z = fVar3 * *(float *)((long)&pIVar2[1].interfaceType + 4);
			value.y = fVar3 * *(float *)&pIVar2[1].interfaceType;
			value.x = fVar3 * *(float *)&pIVar2.field_0xc;
			UnityEngine_Transform.set_localScale(this,value);
			Courtwork_FX_BurnoutFX.Restart(__this_00,false,method_00);
		}
		return __this_00;
	}

	private void Update()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		System_Collections_Generic_List_ParticleSystem__o *__this_00;
		UnityEngine_Object_o *exists;
		UnityEngine_ParticleSystem_o *pUVar5;
		UnityEngine_GameObject_o *pUVar6;
		Courtwork_FX_BurnoutFX_Pose_o *p;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		undefined8 uVar7;
		undefined8 extraout_x1_03;
		undefined8 extraout_x1_04;
		MethodInfo *pMVar8;
		MethodInfo *in_x2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		ulong uVar10;
		longlong lVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_ParticleSystem_array *pUVar13;
		ulong uVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		Courtwork_FX_BurnoutFX_Pose_o CStack_264;
		Courtwork_FX_BurnoutFX_Pose_o CStack_210;
		Courtwork_FX_BurnoutFX_Pose_o CStack_1bc;
		Courtwork_FX_BurnoutFX_Pose_o CStack_168;
		Courtwork_FX_BurnoutFX_Pose_o CStack_114;
		Courtwork_FX_BurnoutFX_Pose_o CStack_c0;

		if ((this.phase == 0) || (this.manualSimulation != false)) {
			return;
		}
		fVar16 = UnityEngine_Time.get_deltaTime();
		fVar16 = (float)NEON_fminnm(fVar16,0x3dcccccd);
		CStack_c0.heading.z = 0.0;
		CStack_c0.gPitch = 0.0;
		CStack_c0.gRoll = 0.0;
		CStack_c0.tiltPitch = 0.0;
		CStack_c0.tiltRoll = 0.0;
		CStack_c0.steer = 0.0;
		CStack_c0.slide = 0.0;
		CStack_c0.hop = 0.0;
		CStack_c0.squash = 0.0;
		CStack_c0.rearSpin = 0.0;
		CStack_c0.frontSpin = 0.0;
		CStack_c0.speed = 0.0;
		CStack_c0.scale = 0.0;
		CStack_c0.heading.x = 0.0;
		CStack_c0.heading.y = 0.0;
		CStack_c0.wobble = 0.0;
		CStack_c0.visible = false;
		CStack_c0.grounded = false;
		CStack_c0.skidding = false;
		CStack_c0._71_1_ = 0;
		CStack_c0.pos.z = 0.0;
		CStack_c0.yaw = 0.0;
		CStack_c0.pos.x = 0.0;
		CStack_c0.pos.y = 0.0;
		if (this.phase == 0) {
			return;
		}
		if (this.phase == 3) {
			return;
		}
		fVar15 = 0.0;
		if (0.0 <= fVar16) {
			fVar15 = fVar16;
		}
		fVar16 = fVar15 + this.age;
		this.age = fVar16;
		if (this.manualSimulation != false) {
			__this_00 = this.running;
			if (__this_00 != null) {
				iVar4 = 0;
				bVar3 = false;
				do {
					if (__this_00._size <= iVar4) {
						fVar16 = this.age;
						bVar3 = !bVar3;
						goto LAB_029be054;
					}
					in_x2 = 0x0;
					exists =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar4, 0x0);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar2 = UnityEngine_Object.op_Implicit(exists);
					if (bVar2) {
						if ((this.running == null) || (pUVar5 =  System_Collections_Generic_List<__Canon>.get_Item(this.running,iVar4, 0x0), pUVar5 == null)) break;
						in_x2 = 0x0;
						UnityEngine_ParticleSystem.Simulate(pUVar5,fVar15,true,false,false);
					}
					__this_00 = this.running;
					iVar4 = iVar4 + 1;
				} while (__this_00 != null);
			}
			goto LAB_029be03c;
		}
		bVar3 = true;
		LAB_029be054:
		Courtwork_FX_BurnoutFX.Eval(this,fVar16,&CStack_c0,in_x2);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_114,&CStack_c0);
		Courtwork_FX_BurnoutFX.ApplyPose(this,&CStack_114,fVar15,pMVar8);
		pUVar12 = this.carRoot;
		if ((bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Implicit(pUVar12);
		if (bVar3) {
			pUVar12 = this.carRoot;
		}
		else {
			pUVar12 = UnityEngine_Component.get_transform(this);
		}
		if (pUVar12 == null) goto LAB_029be03c;
		UVar19 = UnityEngine_Transform.get_position(pUVar12);
		if ((fVar15 <= 1e-05) || (this.hasPrev == false)) {
			pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar16 = *(float *)&pIVar9.interfaceType;
			fVar17 = *(float *)((long)&pIVar9.interfaceType + 4);
			fVar18 = (float)pIVar9.offset;
		}
		else {
			fVar16 = (UVar19.x - (this.prevCarPos).x) / fVar15;
			fVar17 = (UVar19.y - (this.prevCarPos).y) / fVar15;
			fVar18 = (UVar19.z - (this.prevCarPos).z) / fVar15;
		}
		(this.prevCarPos).x = UVar19.x;
		(this.prevCarPos).y = UVar19.y;
		(this.prevCarPos).z = UVar19.z;
		this.hasPrev = true;
		Courtwork_FX_BurnoutFX.FireEvents(this,p,pMVar8);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_168,&CStack_c0);
		UVar19.y = fVar17;
		UVar19.x = fVar16;
		UVar19.z = fVar18;
		Courtwork_FX_BurnoutFX.UpdateEmission(this,&CStack_168,UVar19,pMVar8);
		pMVar8 = 0x54;
		func_0x05c33a00(&CStack_1bc,&CStack_c0);
		Courtwork_FX_BurnoutFX.UpdateSkid(this,&CStack_1bc,pMVar8);
		if (this.phase == 2) {
			fVar15 = fVar15 + this.fadeClock;
			this.fadeClock = fVar15;
			pMVar8 = method_00;
			if (fVar15 < 1.75) {
		LAB_029be200:
				if (fVar15 < 2.4) goto LAB_029be210;
			}
			else {
				iVar4 = Courtwork_FX_BurnoutFX.LiveParticleCount(this,method_00);
				pMVar8 = extraout_x1;
				if (iVar4 != 0) {
					fVar15 = this.fadeClock;
					goto LAB_029be200;
				}
			}
			this.phase = 3;
			Courtwork_FX_BurnoutFX.SetAllRates(this,0.0,pMVar8);
			pMVar8 = 0x54;
			func_0x05c33a00(&CStack_210,&CStack_c0);
			Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_210,pMVar8);
			pUVar13 = this.allSystems;
			if (pUVar13 == null) {
		LAB_029be03c:
				ThrowNullReferenceException();
			}
			pMVar8 = extraout_x1_00;
			if (0 < (int)pUVar13.Length) {
				uVar14 = 0;
				uVar10 = pUVar13.Length & 0xffffffff;
				do {
					pUVar5 = pUVar13[uVar14];
					bVar3 = UnityEngine_Object.op_Implicit(pUVar5);
					pMVar8 = extraout_x1_01;
					if (bVar3) {
						if (pUVar5 == null) goto LAB_029be03c;
						UnityEngine_ParticleSystem.Clear(pUVar5,true);
						pMVar8 = extraout_x1_02;
					}
					uVar1 = (uint)pUVar13.Length;
					uVar10 = (ulong)uVar1;
					uVar14 = uVar14 + 1;
				} while ((long)uVar14 < (long)(int)uVar1);
			}
			Courtwork_FX_BurnoutFX.ReleaseSkidMesh(this,pMVar8);
			if (this.destroyWhenDone != false) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if (bVar3) {
					pUVar6 = UnityEngine_Component.get_gameObject(this);
					uVar7 = 0;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						uVar7 = extraout_x1_04;
					}
					lVar11 = 0;
					if (pUVar6 != null) {
						lVar11 = pUVar6.m_CachedPtr;
					}
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b9db8 == (code *)0x0) {
						pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
					}
					(*pcRam00000000063b9db8)(0,lVar11);
					return;
				}
			}
		}
		else {
			if ((this.phase == 1) && (this.exitAt + 0.95 <= this.age)) {
				this.phase = 2;
				this.fadeClock = 0.0;
				Courtwork_FX_BurnoutFX.CutLifetimes(this,1.5,method_00);
			}
		LAB_029be210:
			pMVar8 = 0x54;
			func_0x05c33a00(&CStack_264,&CStack_c0);
			Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_264,pMVar8);
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		UnityEngine_Mesh_o **ppUVar2;
		UnityEngine_Object_o *exists;

		ppUVar2 = &this.skidMesh;
		exists = *ppUVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Implicit(exists);
		if (bVar1) {
			bVar1 = UnityEngine_Object.op_Implicit(this.skidFilter);
			if (bVar1) {
				UnityEngine_MeshFilter.set_sharedMesh(this.skidFilter,null);
			}
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isPlaying();
			if (bVar1) {
				UnityEngine_Object.Destroy(*ppUVar2);
			}
			else {
				UnityEngine_Object.DestroyImmediate(*ppUVar2);
			}
			*ppUVar2 = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)ppUVar2 >> 0xc & 0x3f), ((ulong)ppUVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	public void Play()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo_35D41F4 *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar5;
		ulong uVar6;
		UnityEngine_ParticleSystem_array *pUVar7;
		UnityEngine_ParticleSystem_o *pUVar8;
		UnityEngine_ParticleSystem_array *pUVar9;
		ulong uVar10;
		Courtwork_FX_BurnoutFX_Pose_o CStack_160;
		Courtwork_FX_BurnoutFX_Pose_o CStack_10c;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_b8;
		Courtwork_FX_BurnoutFX_Pose_o CStack_b0;

		pMVar4 = 0x0;
		pSVar5 = this.running;
		CStack_b0.heading.z = 0.0;
		UStack_b8.m_ParticleSystem = 0x0;
		this.manualSimulation = false;
		CStack_b0.gPitch = 0.0;
		CStack_b0.gRoll = 0.0;
		CStack_b0.tiltPitch = 0.0;
		CStack_b0.tiltRoll = 0.0;
		CStack_b0.steer = 0.0;
		CStack_b0.slide = 0.0;
		CStack_b0.hop = 0.0;
		CStack_b0.squash = 0.0;
		CStack_b0.rearSpin = 0.0;
		CStack_b0.frontSpin = 0.0;
		CStack_b0.speed = 0.0;
		CStack_b0.scale = 0.0;
		CStack_b0.heading.x = 0.0;
		CStack_b0.heading.y = 0.0;
		CStack_b0.wobble = 0.0;
		CStack_b0.visible = false;
		CStack_b0.grounded = false;
		CStack_b0.skidding = false;
		CStack_b0._71_1_ = 0;
		CStack_b0.pos.z = 0.0;
		CStack_b0.yaw = 0.0;
		CStack_b0.pos.x = 0.0;
		CStack_b0.pos.y = 0.0;
		if (pSVar5 != null) {
			uVar1 = pSVar5._size;
			method_01 = (ulong)uVar1;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar5._items,0,uVar1);
				pMVar4 = extraout_x1_00;
			}
			this.phase = 1;
			this.exitAt = 4.75;
			this.age = 0.0;
			this.fadeClock = 0.0;
			this.collapsed = false;
			this.flashPortalFired = false;
			this.spinRear = 0.0;
			this.spinFront = 0.0;
			this.hasPrev = false;
			this.evAppear = false;
			this.evImpact = false;
			this.evBounce2 = false;
			this.evBackfire1 = false;
			this.evBackfire2 = false;
			this.evExit = false;
			this.evGone = false;
			Courtwork_FX_BurnoutFX.FitToCourt(this,pMVar4);
			Courtwork_FX_BurnoutFX.ResetSkid(this,method_00);
			pUVar9 = this.allSystems;
			if (pUVar9 != null) {
				if ((int)pUVar9.Length < 1) {
					bVar2 = false;
					pMVar4 = extraout_x1_01;
				}
				else {
					bVar2 = false;
					uVar10 = 0;
					uVar6 = pUVar9.Length & 0xffffffff;
					do {
						if (uVar6 <= uVar10) goto LAB_029c137c;
						pUVar8 = pUVar9[uVar10];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
						pMVar4 = extraout_x1_02;
						if (bVar3) {
							if (pUVar8 == null) goto LAB_029c1380;
							UStack_b8 = UnityEngine_ParticleSystem.get_emission(pUVar8);
							UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_b8,true);
							if (this.manualSimulation == false) {
								UnityEngine_ParticleSystem.Clear(pUVar8,true);
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Play(pUVar8,true);
							}
							else {
								method_01 = 0x1;
								UnityEngine_ParticleSystem.Simulate(pUVar8,0.0,true,true,false);
							}
							pMVar4 = Method_System_Collections_Generic_List<ParticleSystem>_Add__;
							pSVar5 = this.running;
							if (pSVar5 == null) goto LAB_029c1380;
							pUVar7 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pUVar7 == null) goto LAB_029c1380;
							uVar1 = pSVar5._size;
							if (uVar1 < (uint)pUVar7.Length) {
								pSVar5._size = uVar1 + 1;
								if ((uint)pUVar7.Length <= uVar1) goto LAB_029c137c;
								pUVar7[(int)uVar1] = pUVar8;
								func_0x02614f88(pUVar7.m_Items + (int)uVar1,pUVar8);
								pMVar4 = extraout_x1_03;
							}
							else {
								method_01 = *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58);
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar5,pUVar8, method_01);
								pMVar4 = extraout_x1_04;
							}
						}
						uVar1 = (uint)pUVar9.Length;
						uVar6 = (ulong)uVar1;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar1);
				}
				pUVar9 = this.pins;
				if (pUVar9 != null) {
					if (0 < (int)pUVar9.Length) {
						uVar10 = 0;
						uVar6 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar6 <= uVar10) {
		LAB_029c137c:
								ThrowIndexOutOfRangeException();
							}
							pUVar8 = pUVar9[uVar10];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
							pMVar4 = extraout_x1_05;
							if (bVar3) {
								if (pUVar8 == null) goto LAB_029c1380;
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Emit(pUVar8,1);
								pMVar4 = extraout_x1_06;
							}
							uVar1 = (uint)pUVar9.Length;
							uVar6 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					Courtwork_FX_BurnoutFX.SetAllRates(this,0.0,pMVar4);
					Courtwork_FX_BurnoutFX.Eval(this,0.0,&CStack_b0,method_01);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_10c,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyPose(this,&CStack_10c,0.0,pMVar4);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_160,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_160,pMVar4);
					return;
				}
			}
		}
		LAB_029c1380:
		ThrowNullReferenceException();
	}

	public void PlayEditorPreview()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *pMVar4;
		MethodInfo_35D41F4 *method_01;
		System_Collections_Generic_List_ParticleSystem__o *pSVar5;
		ulong uVar6;
		UnityEngine_ParticleSystem_array *pUVar7;
		UnityEngine_ParticleSystem_o *pUVar8;
		UnityEngine_ParticleSystem_array *pUVar9;
		ulong uVar10;
		Courtwork_FX_BurnoutFX_Pose_o CStack_160;
		Courtwork_FX_BurnoutFX_Pose_o CStack_10c;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_b8;
		Courtwork_FX_BurnoutFX_Pose_o CStack_b0;

		pMVar4 = 0x1;
		pSVar5 = this.running;
		CStack_b0.heading.z = 0.0;
		UStack_b8.m_ParticleSystem = 0x0;
		this.manualSimulation = true;
		CStack_b0.gPitch = 0.0;
		CStack_b0.gRoll = 0.0;
		CStack_b0.tiltPitch = 0.0;
		CStack_b0.tiltRoll = 0.0;
		CStack_b0.steer = 0.0;
		CStack_b0.slide = 0.0;
		CStack_b0.hop = 0.0;
		CStack_b0.squash = 0.0;
		CStack_b0.rearSpin = 0.0;
		CStack_b0.frontSpin = 0.0;
		CStack_b0.speed = 0.0;
		CStack_b0.scale = 0.0;
		CStack_b0.heading.x = 0.0;
		CStack_b0.heading.y = 0.0;
		CStack_b0.wobble = 0.0;
		CStack_b0.visible = false;
		CStack_b0.grounded = false;
		CStack_b0.skidding = false;
		CStack_b0._71_1_ = 0;
		CStack_b0.pos.z = 0.0;
		CStack_b0.yaw = 0.0;
		CStack_b0.pos.x = 0.0;
		CStack_b0.pos.y = 0.0;
		if (pSVar5 != null) {
			uVar1 = pSVar5._size;
			method_01 = (ulong)uVar1;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar5._items,0,uVar1);
				pMVar4 = extraout_x1_00;
			}
			this.phase = 1;
			this.exitAt = 4.75;
			this.age = 0.0;
			this.fadeClock = 0.0;
			this.collapsed = false;
			this.flashPortalFired = false;
			this.spinRear = 0.0;
			this.spinFront = 0.0;
			this.hasPrev = false;
			this.evAppear = false;
			this.evImpact = false;
			this.evBounce2 = false;
			this.evBackfire1 = false;
			this.evBackfire2 = false;
			this.evExit = false;
			this.evGone = false;
			Courtwork_FX_BurnoutFX.FitToCourt(this,pMVar4);
			Courtwork_FX_BurnoutFX.ResetSkid(this,method_00);
			pUVar9 = this.allSystems;
			if (pUVar9 != null) {
				if ((int)pUVar9.Length < 1) {
					bVar2 = false;
					pMVar4 = extraout_x1_01;
				}
				else {
					bVar2 = false;
					uVar10 = 0;
					uVar6 = pUVar9.Length & 0xffffffff;
					do {
						if (uVar6 <= uVar10) goto LAB_029c137c;
						pUVar8 = pUVar9[uVar10];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
						pMVar4 = extraout_x1_02;
						if (bVar3) {
							if (pUVar8 == null) goto LAB_029c1380;
							UStack_b8 = UnityEngine_ParticleSystem.get_emission(pUVar8);
							UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_b8,true);
							if (this.manualSimulation == false) {
								UnityEngine_ParticleSystem.Clear(pUVar8,true);
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Play(pUVar8,true);
							}
							else {
								method_01 = 0x1;
								UnityEngine_ParticleSystem.Simulate(pUVar8,0.0,true,true,false);
							}
							pMVar4 = Method_System_Collections_Generic_List<ParticleSystem>_Add__;
							pSVar5 = this.running;
							if (pSVar5 == null) goto LAB_029c1380;
							pUVar7 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pUVar7 == null) goto LAB_029c1380;
							uVar1 = pSVar5._size;
							if (uVar1 < (uint)pUVar7.Length) {
								pSVar5._size = uVar1 + 1;
								if ((uint)pUVar7.Length <= uVar1) goto LAB_029c137c;
								pUVar7[(int)uVar1] = pUVar8;
								func_0x02614f88(pUVar7.m_Items + (int)uVar1,pUVar8);
								pMVar4 = extraout_x1_03;
							}
							else {
								method_01 = *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58);
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar5,pUVar8, method_01);
								pMVar4 = extraout_x1_04;
							}
						}
						uVar1 = (uint)pUVar9.Length;
						uVar6 = (ulong)uVar1;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar1);
				}
				pUVar9 = this.pins;
				if (pUVar9 != null) {
					if (0 < (int)pUVar9.Length) {
						uVar10 = 0;
						uVar6 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar6 <= uVar10) {
		LAB_029c137c:
								ThrowIndexOutOfRangeException();
							}
							pUVar8 = pUVar9[uVar10];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
							pMVar4 = extraout_x1_05;
							if (bVar3) {
								if (pUVar8 == null) goto LAB_029c1380;
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Emit(pUVar8,1);
								pMVar4 = extraout_x1_06;
							}
							uVar1 = (uint)pUVar9.Length;
							uVar6 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					Courtwork_FX_BurnoutFX.SetAllRates(this,0.0,pMVar4);
					Courtwork_FX_BurnoutFX.Eval(this,0.0,&CStack_b0,method_01);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_10c,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyPose(this,&CStack_10c,0.0,pMVar4);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_160,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_160,pMVar4);
					return;
				}
			}
		}
		LAB_029c1380:
		ThrowNullReferenceException();
	}

	public void Collapse()
	{
		float fVar1;

		if (((this.phase == 1) && (this.collapsed == false)) && (this.age < this.exitAt)) {
			fVar1 = this.age + 0.05;
			this.collapsed = true;
			if (fVar1 <= 1.9) {
				fVar1 = 1.9;
			}
			this.exitAt = fVar1;
			return;
		}
		return;
	}

	private void Restart(bool simulateManually)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo_35D41F4 *method_01;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_ParticleSystem__o *pSVar5;
		ulong uVar6;
		UnityEngine_ParticleSystem_array *pUVar7;
		UnityEngine_ParticleSystem_o *pUVar8;
		UnityEngine_ParticleSystem_array *pUVar9;
		ulong uVar10;
		Courtwork_FX_BurnoutFX_Pose_o CStack_160;
		Courtwork_FX_BurnoutFX_Pose_o CStack_10c;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_b8;
		Courtwork_FX_BurnoutFX_Pose_o CStack_b0;

		pMVar4 = (ulong)simulateManually;
		pSVar5 = this.running;
		CStack_b0.heading.z = 0.0;
		UStack_b8.m_ParticleSystem = 0x0;
		this.manualSimulation = simulateManually;
		CStack_b0.gPitch = 0.0;
		CStack_b0.gRoll = 0.0;
		CStack_b0.tiltPitch = 0.0;
		CStack_b0.tiltRoll = 0.0;
		CStack_b0.steer = 0.0;
		CStack_b0.slide = 0.0;
		CStack_b0.hop = 0.0;
		CStack_b0.squash = 0.0;
		CStack_b0.rearSpin = 0.0;
		CStack_b0.frontSpin = 0.0;
		CStack_b0.speed = 0.0;
		CStack_b0.scale = 0.0;
		CStack_b0.heading.x = 0.0;
		CStack_b0.heading.y = 0.0;
		CStack_b0.wobble = 0.0;
		CStack_b0.visible = false;
		CStack_b0.grounded = false;
		CStack_b0.skidding = false;
		CStack_b0._71_1_ = 0;
		CStack_b0.pos.z = 0.0;
		CStack_b0.yaw = 0.0;
		CStack_b0.pos.x = 0.0;
		CStack_b0.pos.y = 0.0;
		if (pSVar5 != null) {
			uVar1 = pSVar5._size;
			method_01 = (ulong)uVar1;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < (int)uVar1) {
				System_Array.Clear(pSVar5._items,0,uVar1);
				pMVar4 = extraout_x1_00;
			}
			this.phase = 1;
			this.exitAt = 4.75;
			this.age = 0.0;
			this.fadeClock = 0.0;
			this.collapsed = false;
			this.flashPortalFired = false;
			this.spinRear = 0.0;
			this.spinFront = 0.0;
			this.hasPrev = false;
			this.evAppear = false;
			this.evImpact = false;
			this.evBounce2 = false;
			this.evBackfire1 = false;
			this.evBackfire2 = false;
			this.evExit = false;
			this.evGone = false;
			Courtwork_FX_BurnoutFX.FitToCourt(this,pMVar4);
			Courtwork_FX_BurnoutFX.ResetSkid(this,method_00);
			pUVar9 = this.allSystems;
			if (pUVar9 != null) {
				if ((int)pUVar9.Length < 1) {
					bVar2 = false;
					pMVar4 = extraout_x1_01;
				}
				else {
					bVar2 = false;
					uVar10 = 0;
					uVar6 = pUVar9.Length & 0xffffffff;
					do {
						if (uVar6 <= uVar10) goto LAB_029c137c;
						pUVar8 = pUVar9[uVar10];
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
						pMVar4 = extraout_x1_02;
						if (bVar3) {
							if (pUVar8 == null) goto LAB_029c1380;
							UStack_b8 = UnityEngine_ParticleSystem.get_emission(pUVar8);
							UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_b8,true);
							if (this.manualSimulation == false) {
								UnityEngine_ParticleSystem.Clear(pUVar8,true);
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Play(pUVar8,true);
							}
							else {
								method_01 = 0x1;
								UnityEngine_ParticleSystem.Simulate(pUVar8,0.0,true,true,false);
							}
							pMVar4 = Method_System_Collections_Generic_List<ParticleSystem>_Add__;
							pSVar5 = this.running;
							if (pSVar5 == null) goto LAB_029c1380;
							pUVar7 = pSVar5._items;
							pSVar5._version = pSVar5._version + 1;
							if (pUVar7 == null) goto LAB_029c1380;
							uVar1 = pSVar5._size;
							if (uVar1 < (uint)pUVar7.Length) {
								pSVar5._size = uVar1 + 1;
								if ((uint)pUVar7.Length <= uVar1) goto LAB_029c137c;
								pUVar7[(int)uVar1] = pUVar8;
								func_0x02614f88(pUVar7.m_Items + (int)uVar1,pUVar8);
								pMVar4 = extraout_x1_03;
							}
							else {
								method_01 = *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58);
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar5,pUVar8, method_01);
								pMVar4 = extraout_x1_04;
							}
						}
						uVar1 = (uint)pUVar9.Length;
						uVar6 = (ulong)uVar1;
						uVar10 = uVar10 + 1;
					} while ((long)uVar10 < (long)(int)uVar1);
				}
				pUVar9 = this.pins;
				if (pUVar9 != null) {
					if (0 < (int)pUVar9.Length) {
						uVar10 = 0;
						uVar6 = pUVar9.Length & 0xffffffff;
						do {
							if (uVar6 <= uVar10) {
		LAB_029c137c:
								ThrowIndexOutOfRangeException();
							}
							pUVar8 = pUVar9[uVar10];
							if (!bVar2) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar2 = true;
							}
							bVar3 = UnityEngine_Object.op_Implicit(pUVar8);
							pMVar4 = extraout_x1_05;
							if (bVar3) {
								if (pUVar8 == null) goto LAB_029c1380;
								method_01 = 0x0;
								UnityEngine_ParticleSystem.Emit(pUVar8,1);
								pMVar4 = extraout_x1_06;
							}
							uVar1 = (uint)pUVar9.Length;
							uVar6 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					Courtwork_FX_BurnoutFX.SetAllRates(this,0.0,pMVar4);
					Courtwork_FX_BurnoutFX.Eval(this,0.0,&CStack_b0,method_01);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_10c,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyPose(this,&CStack_10c,0.0,pMVar4);
					pMVar4 = 0x54;
					func_0x05c33a00(&CStack_160,&CStack_b0);
					Courtwork_FX_BurnoutFX.ApplyVisuals(this,&CStack_160,pMVar4);
					return;
				}
			}
		}
		LAB_029c1380:
		ThrowNullReferenceException();
	}

	private void FitToCourt()
	{
		float *pfVar1;
		float *pfVar2;
		Il2CppClass *pIVar3;
		UnityEngine_Object_c *pUVar4;
		bool bVar5;
		UnityEngine_Transform_o *pUVar6;
		Courtwork_FX_BurnoutFX_o *__this_00;
		long lVar7;
		long *plVar8;
		long *plVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar10;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *in_x2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		undefined8 uVar12;
		uint uVar13;
		long lVar14;
		ulong uVar15;
		ulong uVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float s;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float expected;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o xz;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o centre;
		UnityEngine_Vector3_o fwd;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o in_stack_fffffffffffffe20;
		float fStack_1c4;
		float fStack_1c0;
		float fStack_1bc;
		float fStack_1b8;
		float fStack_19c;
		float fStack_198;
		UnityEngine_Vector3_o aUStack_194 [6];
		undefined8 uStack_14c;
		float fStack_144;
		Courtwork_FX_BurnoutFX_Pose_o CStack_140;
		UnityEngine_RaycastHit_o UStack_e0;
		float fStack_a4;

		fStack_a4 = 0.0;
		CStack_140.heading.z = 0.0;
		UStack_e0.m_Point.z = 0.0;
		UStack_e0.m_Normal.x = 0.0;
		UStack_e0.m_Point.x = 0.0;
		UStack_e0.m_Point.y = 0.0;
		CStack_140.pos.z = 0.0;
		CStack_140.yaw = 0.0;
		CStack_140.pos.x = 0.0;
		CStack_140.pos.y = 0.0;
		CStack_140.gPitch = 0.0;
		CStack_140.gRoll = 0.0;
		CStack_140.tiltPitch = 0.0;
		CStack_140.tiltRoll = 0.0;
		CStack_140.steer = 0.0;
		CStack_140.slide = 0.0;
		CStack_140.hop = 0.0;
		CStack_140.squash = 0.0;
		CStack_140.rearSpin = 0.0;
		CStack_140.frontSpin = 0.0;
		CStack_140.speed = 0.0;
		CStack_140.scale = 0.0;
		CStack_140.heading.x = 0.0;
		CStack_140.heading.y = 0.0;
		CStack_140.wobble = 0.0;
		CStack_140.visible = false;
		CStack_140.grounded = false;
		CStack_140.skidding = false;
		CStack_140._71_1_ = 0;
		UStack_e0.m_FaceID = 0;
		UStack_e0.m_Distance = 0.0;
		UStack_e0.m_Normal.y = 0.0;
		UStack_e0.m_Normal.z = 0.0;
		UStack_e0.m_Collider.m_rawData = 0;
		UStack_e0.m_UV.x = 0.0;
		UStack_e0.m_UV.y = 0.0;
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 == null) goto LAB_029c1d58;
		UVar30 = UnityEngine_Transform.get_position(pUVar6);
		fVar29 = UVar30.z;
		fVar24 = UVar30.y;
		fVar18 = UVar30.x;
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 == null) goto LAB_029c1d58;
		UVar30 = UnityEngine_Transform.get_lossyScale(pUVar6);
		s = 0.01;
		if (0.01 <= UVar30.y) {
			s = UVar30.y;
		}
		pUVar6 = UnityEngine_Component.get_transform(this);
		if (pUVar6 == null) goto LAB_029c1d58;
		UVar30 = UnityEngine_Transform.get_forward(pUVar6);
		fVar27 = UVar30.z;
		fVar25 = UVar30.y;
		fVar22 = UVar30.x;
		pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		fVar19 = (float)pIVar11[1].offset;
		UVar30.z = *(float *)&pIVar11[1].field_0xc;
		fVar20 = *(float *)&pIVar11[2].interfaceType;
		fVar21 = fVar20 * fVar20 + fVar19 * fVar19 + UVar30.z * UVar30.z;
		if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar21) {
			fVar21 = (fVar27 * fVar20 + fVar22 * fVar19 + fVar25 * UVar30.z) / fVar21;
			fVar22 = fVar22 - fVar19 * fVar21;
			fVar25 = fVar25 - UVar30.z * fVar21;
			fVar27 = fVar27 - fVar20 * fVar21;
		}
		UVar30.z = fVar22 * fVar22 + fVar25 * fVar25 + fVar27 * fVar27;
		if (UVar30.z <= 0.0001) {
			fVar22 = (float)pIVar11[4].offset;
			fVar25 = *(float *)&pIVar11[4].field_0xc;
			fVar27 = *(float *)&pIVar11[5].interfaceType;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UVar30.z = SQRT(UVar30.z);
			if (UVar30.z <= 1e-05) {
				pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar22 = *(float *)&pIVar11.interfaceType;
				fVar25 = *(float *)((long)&pIVar11.interfaceType + 4);
				fVar27 = (float)pIVar11.offset;
			}
			else {
				fVar22 = fVar22 / UVar30.z;
				pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar25 = fVar25 / UVar30.z;
				fVar27 = fVar27 / UVar30.z;
			}
		}
		UVar30.z = *(float *)&pIVar11[1].field_0xc;
		fVar19 = *(float *)&pIVar11[2].interfaceType;
		fVar21 = (float)pIVar11[1].offset;
		fStack_1b8 = fVar27 * UVar30.z - fVar25 * fVar19;
		fVar19 = fVar22 * fVar19 - fVar27 * fVar21;
		fVar21 = fVar25 * fVar21 - fVar22 * UVar30.z;
		__this_00 = System_Math_TypeInfo;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			__this_00 = func_0x02615088();
		}
		UVar30.z = SQRT(fVar21 * fVar21 + fStack_1b8 * fStack_1b8 + fVar19 * fVar19);
		if (UVar30.z <= 1e-05) {
			pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fStack_1b8 = *(float *)&pIVar11.interfaceType;
			fVar19 = *(float *)((long)&pIVar11.interfaceType + 4);
			fVar21 = (float)pIVar11.offset;
		}
		else {
			fStack_1b8 = fStack_1b8 / UVar30.z;
			fVar19 = fVar19 / UVar30.z;
			fVar21 = fVar21 / UVar30.z;
		}
		fStack_1c0 = this.circleDistance;
		fVar28 = this.circleRadius;
		this.hasFloor = false;
		UVar30.z = s * fStack_1c0;
		expected = fVar24 - s * this.rimHeight;
		fVar20 = fVar18 + fVar22 * UVar30.z;
		this.floorY = expected;
		UVar30.y = fVar24 + fVar25 * UVar30.z;
		UVar30.z = fVar29 + fVar27 * UVar30.z;
		UVar30.x = fVar20;
		bVar5 = Courtwork_FX_BurnoutFX.FloorAt(__this_00,UVar30,expected,s,&fStack_a4,in_x2);
		fStack_1bc = 0.0;
		fStack_1c4 = fVar28;
		if (!bVar5) {
		LAB_029c1a50:
			this.radius = fStack_1c4;
			fVar29 = this.floorY;
			UVar30.z = fVar21 * s * fStack_1bc + UVar30.z;
			fVar18 = this.dropHeight;
			fVar20 = fStack_1b8 * s * fStack_1bc + fVar20;
			this.height = fVar18;
			fVar24 = fVar18;
			if (this.hasFloor != false) {
				pIVar11 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar18 = s * 1.5;
				fVar19 = (float)pIVar11[1].offset;
				fVar21 = *(float *)&pIVar11[1].field_0xc;
				fVar24 = *(float *)&pIVar11[2].interfaceType;
				UVar31 = *&pIVar11[1].offset;
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				in_x2 = 0x1;
				origin.y = fVar29 + fVar18 * fVar21;
				origin.x = fVar20 + fVar18 * fVar19;
				origin.z = UVar30.z + fVar18 * fVar24;
				bVar5 = UnityEngine_Physics.Raycast(origin,UVar31,&UStack_e0,s * 40.0,-1,1);
				if (bVar5) {
					fVar19 = (UStack_e0.m_Point.y - this.floorY) / s + -1.4;
					fVar24 = this.dropHeight;
					fVar18 = 4.5;
					if ((4.5 <= fVar19) && (fVar18 = fVar19, fVar24 < fVar19)) {
						fVar18 = fVar24;
					}
					this.height = fVar18;
				}
				else {
					fVar18 = this.height;
					fVar24 = this.dropHeight;
				}
			}
			pUVar4 = UnityEngine_Object_TypeInfo;
			fVar24 = (fVar18 + 0.5) / fVar24;
			fVar18 = 0.0;
			if ((0.0 <= fVar24) && (fVar18 = fVar24, 1.0 < fVar24)) {
				fVar18 = 1.0;
			}
			this.exitClimb = fVar18;
			pUVar6 = this.arena;
			if (*(int *)&pUVar4.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = UnityEngine_Object.op_Implicit(pUVar6);
			pMVar10 = extraout_x1_02;
			if (bVar5) {
				pUVar6 = this.arena;
				fVar18 = (float)func_0x05c33a40(fVar22,fVar27);
				aUStack_194[0].x = 0.0;
				aUStack_194[0].z = 0.0;
				aUStack_194[0].y = fVar18 * 57.29578 * 0.017453292;
				rotation = UnityEngine_Quaternion.Internal_FromEulerRad(aUStack_194);
				if (pUVar6 == null) {
		LAB_029c1d58:
					ThrowNullReferenceException();
				}
				position.y = fVar29;
				position.x = fVar20;
				position.z = UVar30.z;
				UnityEngine_Transform.SetPositionAndRotation(pUVar6,position,rotation);
				pMVar10 = extraout_x1_03;
			}
			this.omegaMax = 7.1642966;
			centre.y = fVar29;
			centre.x = fVar20;
			centre.z = UVar30.z;
			fwd.y = fVar25;
			fwd.x = fVar22;
			fwd.z = fVar27;
			fVar18 = Courtwork_FX_BurnoutFX.ExitSide(this,centre,fwd,s,this.radius,pMVar10);
			fVar18 = *(float *)(&UNK_011089c0 /* constant table: float[] {-1.570796, 1.570796, 1.074, 0.074} or int[] {-1077342245, 1070141403, 1065973973, 1033342288} */ + (ulong)(fVar18 < 0.0) * 4);
			this.thetaEnd = fVar18;
			this.theta0 = fVar18 + -20.420353;
			func_0x05c33a10(&fStack_198,&fStack_19c);
			fVar18 = this.radius;
			(this.landPos).x = fStack_19c * fVar18;
			(this.landPos).y = fVar18 * 0.0;
			this.exitAt = 4.75;
			(this.landPos).z = fStack_198 * fVar18;
			Courtwork_FX_BurnoutFX.Eval(this,5.7,&CStack_140,in_x2);
			(this.exitEndPos).x = CStack_140.pos.x;
			(this.exitEndPos).y = CStack_140.pos.y;
			(this.exitEndPos).z = CStack_140.pos.z;
			func_0x05c33a00(aUStack_194,&CStack_140,0x54);
			(this.exitDir).z = fStack_144;
			(this.exitDir).x = (float)(undefined4)uStack_14c;
			(this.exitDir).y = (float)uStack_14c._4_4_;
			return;
		}
		this.hasFloor = true;
		pIVar3 = float___TypeInfo;
		this.floorY = fStack_a4;
		lVar7 = func_0x02614ff8(pIVar3,5);
		if (lVar7 == 0) goto LAB_029c1d58;
		uVar13 = *(uint *)(lVar7 + 0x18);
		if ((((uVar13 == 0) || (*(float *)(lVar7 + 0x20) = this.circleDistance, uVar13 == 1)) || (*(float *)(lVar7 + 0x24) = this.circleDistance + -0.4, uVar13 < 3)) || ((*(float *)(lVar7 + 0x28) = this.circleDistance + 0.6, uVar13 == 3 || (*(float *)(lVar7 + 0x2c) = this.circleDistance + -0.8, uVar13 < 5)))) {
		LAB_029c1d54:
			ThrowIndexOutOfRangeException();
		}
		*(float *)(lVar7 + 0x30) = this.circleDistance + 1.2;
		plVar8 = (long *)func_0x02614ff8(float___TypeInfo,5);
		if (plVar8 == (long *)0x0) {
		LAB_029c1d5c:
			uVar12 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if (plVar8[3] * (ulong)*(uint *)(*plVar8 + 0xfc) < 0x15) {
				func_0x05c33a00(plVar8 + 4,_DAT_06081d00);
				plVar9 = (long *)func_0x02614ff8(float___TypeInfo,4);
				if (plVar9 == (long *)0x0) goto LAB_029c1d5c;
				lVar14 = plVar9[3];
				in_x2 = (lVar14 * (ulong)*(uint *)(*plVar9 + 0xfc));
				if (in_x2 < 0x11) {
					func_0x05c33a00(plVar9 + 4,_DAT_06081b48);
					if ((int)lVar14 < 1) {
						fStack_1c4 = fVar28 * 0.58;
					}
					else {
						uVar12 = *(undefined8 *)(lVar7 + 0x18);
						uVar15 = 0;
						fStack_1bc = 0.0;
						pMVar10 = extraout_x1;
						do {
							if ((int)uVar12 < 1) {
								bVar5 = false;
							}
							else {
								uVar13 = *(uint *)(plVar8 + 3);
								uVar16 = 0;
								pfVar1 = (float *)((long)plVar9 + uVar15 * 4 + 0x20);
								do {
									if ((int)uVar13 < 1) {
										bVar5 = false;
									}
									else {
										uVar17 = 0;
										pfVar2 = (float *)(lVar7 + uVar16 * 4 + 0x20);
										do {
											if (((*(uint *)(lVar7 + 0x18) <= uVar16) || (uVar13 <= uVar17)) || (*(uint *)(plVar9 + 3) <= uVar15)) goto LAB_029c1d54;
											UVar30.z = s * *pfVar2;
											fVar20 = s * *(float *)((long)plVar8 + uVar17 * 4 + 0x20);
											fVar23 = fVar29 + fVar27 * UVar30.z + fVar21 * fVar20;
											fVar26 = fVar24 + fVar25 * UVar30.z + fVar19 * fVar20;
											UVar30.z = fVar18 + fVar22 * UVar30.z + fStack_1b8 * fVar20;
											UVar31.y = fVar26;
											UVar31.x = UVar30.z;
											UVar31.z = fVar23;
											bVar5 = Courtwork_FX_BurnoutFX.RingClear(this,UVar31,fVar28 * *pfVar1,expected,s, in_stack_fffffffffffffe20,pMVar10);
											if (bVar5) {
												if (((*(uint *)(lVar7 + 0x18) <= uVar16) || (*(uint *)(plVar8 + 3) <= uVar17)) || (*(uint *)(plVar9 + 3) <= uVar15)) goto LAB_029c1d54;
												fStack_1c4 = fVar28 * *pfVar1;
												fStack_1c0 = *pfVar2;
												fStack_1bc = *(float *)((long)plVar8 + uVar17 * 4 + 0x20);
												xz.y = fVar26;
												xz.x = UVar30.z;
												xz.z = fVar23;
												Courtwork_FX_BurnoutFX.FloorAt(0x1,xz,expected,s,&this.floorY,in_x2);
												uVar13 = *(uint *)(plVar8 + 3);
												pMVar10 = extraout_x1_01;
												break;
											}
											uVar13 = *(uint *)(plVar8 + 3);
											uVar17 = uVar17 + 1;
											pMVar10 = extraout_x1_00;
										} while ((long)uVar17 < (long)(int)uVar13);
										uVar12 = *(undefined8 *)(lVar7 + 0x18);
									}
									uVar16 = uVar16 + 1;
								} while (((long)uVar16 < (long)(int)uVar12) && (bVar5 == false));
								lVar14 = plVar9[3];
							}
							uVar15 = uVar15 + 1;
						} while (((long)uVar15 < (long)(int)lVar14) && (bVar5 == false));
						fVar20 = fVar18 + fVar22 * s * fStack_1c0;
						UVar30.z = fVar29 + fVar27 * s * fStack_1c0;
						if (bVar5 == false) {
							fStack_1c4 = fVar28 * 0.58;
						}
					}
					goto LAB_029c1a50;
				}
			}
			uVar12 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar12,0);
	}

	private float ExitSide(Vector3 centre, Vector3 fwd, float s, float r)
	{
		undefined1 auVar1 [12];
		undefined1 auVar2 [12];
		Courtwork_FX_BurnoutFX_c *method_00;
		MethodInfo *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_Vector3_o UVar8;
		UnityEngine_Vector3_o from;
		UnityEngine_Vector3_o from_00;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_78;
		UnityEngine_Vector3_o UStack_6c;

		if (this.hasFloor == false) {
			fVar6 = 1.0;
		}
		else {
			pIVar3 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			UStack_78.x = (float)pIVar3[1].offset;
			UStack_78.y = *(float *)&pIVar3[1].field_0xc;
			UStack_78.z = *(float *)&pIVar3[2].interfaceType;
			UStack_6c.x = fwd.x;
			UStack_6c.y = fwd.y;
			UStack_6c.z = fwd.z;
			rotation = UnityEngine_Quaternion.Internal_LookRotation(&UStack_6c,&UStack_78);
			auVar1._4_4_ = -(r * s);
			auVar1._0_4_ = s * 0.9;
			auVar1._8_4_ = 0;
			UVar7 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(auVar1 << 0x20));
			UVar8 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[3].field_0xc);
			method_00 = Courtwork_FX_BurnoutFX_TypeInfo;
			if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			from.y = centre.y + UVar7.y;
			from.x = centre.x + UVar7.x;
			from.z = centre.z + UVar7.z;
			fVar4 = Courtwork_FX_BurnoutFX.ClearRun(from,UVar8,s,method_00);
			auVar2._4_4_ = s * r;
			auVar2._0_4_ = s * 0.9;
			auVar2._8_4_ = 0;
			UVar7 = UnityEngine_Quaternion.op_Multiply(rotation,(UnityEngine_Vector3_o)(auVar2 << 0x20));
			UVar8 = UnityEngine_Quaternion.op_Multiply(rotation,* (UnityEngine_Vector3_TypeInfo.interfaceOffsets + 3));
			from_00.y = centre.y + UVar7.y;
			from_00.x = centre.x + UVar7.x;
			from_00.z = centre.z + UVar7.z;
			fVar5 = Courtwork_FX_BurnoutFX.ClearRun(from_00,UVar8,s,method_01);
			fVar6 = 1.0;
			if (fVar4 < fVar5) {
				fVar6 = -1.0;
			}
		}
		return fVar6;
	}

	private static float ClearRun(Vector3 from, Vector3 dir, float s)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_Collider_o *pUVar5;
		UnityEngine_Object_o *exists;
		UnityEngine_Rigidbody_o *this;
		ulong uVar6;
		ulong uVar7;
		UnityEngine_RaycastHit_o *pUVar8;
		float fVar9;
		UnityEngine_RaycastHit_o UStack_b0;

		UStack_b0.m_FaceID = 0;
		UStack_b0.m_Distance = 0.0;
		UStack_b0.m_Normal.y = 0.0;
		UStack_b0.m_Normal.z = 0.0;
		UStack_b0.m_Collider.m_rawData = 0;
		UStack_b0.m_UV.x = 0.0;
		UStack_b0.m_UV.y = 0.0;
		UStack_b0.m_Point.z = 0.0;
		UStack_b0.m_Normal.x = 0.0;
		UStack_b0.m_Point.x = 0.0;
		UStack_b0.m_Point.y = 0.0;
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar9 = 9.0;
		pUVar4 = UnityEngine_Physics.RaycastAll(from,dir,s * 9.0,-1,1);
		if (pUVar4 != null) {
			if (0 < (int)pUVar4.Length) {
				fVar9 = 9.0;
				bVar2 = false;
				uVar7 = 0;
				uVar6 = pUVar4.Length & 0xffffffff;
				pUVar8 = pUVar4.m_Items;
				do {
					UStack_b0.m_FaceID = pUVar8.m_FaceID;
					UStack_b0.m_Distance = pUVar8.m_Distance;
					UStack_b0.m_Normal.y = (pUVar8.m_Normal).y;
					UStack_b0.m_Normal.z = (pUVar8.m_Normal).z;
					UStack_b0.m_Collider.m_rawData = (pUVar8.m_Collider).m_rawData;
					UStack_b0.m_UV = pUVar8.m_UV;
					UStack_b0._8_8_ = *(undefined8 *)&(pUVar8.m_Point).z;
					UStack_b0.m_Point.x = (pUVar8.m_Point).x;
					UStack_b0.m_Point.y = (pUVar8.m_Point).y;
					pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
					if (pUVar5 == null) goto LAB_029c26c4;
					exists =  UnityEngine_Collider.get_attachedRigidbody(pUVar5);
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Implicit(exists);
					if (bVar3) {
						pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_b0);
						if ((pUVar5 == null) || (this = UnityEngine_Collider.get_attachedRigidbody(pUVar5), this == null)) goto LAB_029c26c4;
						bVar3 = UnityEngine_Rigidbody.get_isKinematic(this);
						if (bVar3) goto LAB_029c2668;
					}
					else {
		LAB_029c2668:
						if (UStack_b0.m_Normal.y <= 0.8) {
							if (UStack_b0.m_Distance / s <= fVar9) {
								fVar9 = UStack_b0.m_Distance / s;
							}
						}
					}
					uVar1 = (uint)pUVar4.Length;
					uVar6 = (ulong)uVar1;
					uVar7 = uVar7 + 1;
					pUVar8 = pUVar8 + 1;
				} while ((long)uVar7 < (long)(int)uVar1);
			}
			return fVar9;
		}
		LAB_029c26c4:
		ThrowNullReferenceException();
	}

	private bool FloorAt(Vector3 xz, float expected, float s, out float y)
	{
		uint uVar1;
		UnityEngine_Vector3_o direction;
		bool bVar2;
		bool bVar3;
		UnityEngine_RaycastHit_array *pUVar4;
		UnityEngine_Collider_o *pUVar5;
		UnityEngine_Object_o *exists;
		UnityEngine_Rigidbody_o *__this_00;
		ulong uVar6;
		bool bVar7;
		ulong uVar8;
		UnityEngine_RaycastHit_o *pUVar9;
		float fVar10;
		UnityEngine_Vector3_o origin;
		UnityEngine_RaycastHit_o UStack_c0;

		origin.z = xz.z;
		origin.x = xz.x;
		*y = expected;
		UStack_c0.m_FaceID = 0;
		UStack_c0.m_Distance = 0.0;
		UStack_c0.m_Normal.y = 0.0;
		UStack_c0.m_Normal.z = 0.0;
		UStack_c0.m_Collider.m_rawData = 0;
		UStack_c0.m_UV.x = 0.0;
		UStack_c0.m_UV.y = 0.0;
		UStack_c0.m_Point.z = 0.0;
		UStack_c0.m_Normal.x = 0.0;
		UStack_c0.m_Point.x = 0.0;
		UStack_c0.m_Point.y = 0.0;
		direction = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		origin.y = s * 1.4 + expected;
		pUVar4 = UnityEngine_Physics.RaycastAll(origin,direction,s * 3.0,-1,1);
		if (pUVar4 != null) {
			if ((int)pUVar4.Length < 1) {
				bVar7 = false;
			}
			else {
				bVar2 = false;
				bVar7 = false;
				uVar8 = 0;
				uVar6 = pUVar4.Length & 0xffffffff;
				fVar10 = s * 0.4;
				pUVar9 = pUVar4.m_Items;
				do {
					UStack_c0._8_8_ = *(undefined8 *)&(pUVar9.m_Point).z;
					UStack_c0.m_Point.x = (pUVar9.m_Point).x;
					UStack_c0.m_Point.y = (pUVar9.m_Point).y;
					UStack_c0.m_FaceID = pUVar9.m_FaceID;
					UStack_c0.m_Distance = pUVar9.m_Distance;
					UStack_c0.m_Normal.y = (pUVar9.m_Normal).y;
					UStack_c0.m_Normal.z = (pUVar9.m_Normal).z;
					UStack_c0.m_Collider.m_rawData = (pUVar9.m_Collider).m_rawData;
					UStack_c0.m_UV = pUVar9.m_UV;
					if (0.8 <= UStack_c0.m_Normal.y) {
						pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
						if (pUVar5 == null) goto LAB_029c1fb4;
						exists =  UnityEngine_Collider.get_attachedRigidbody(pUVar5);
						if (!bVar2) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = true;
						}
						bVar3 = UnityEngine_Object.op_Implicit(exists);
						if (bVar3) {
							pUVar5 = UnityEngine_RaycastHit.get_collider(&UStack_c0);
							if ((pUVar5 == null) || (__this_00 = UnityEngine_Collider.get_attachedRigidbody(pUVar5), __this_00 == null)) goto LAB_029c1fb4;
							bVar3 = UnityEngine_Rigidbody.get_isKinematic(__this_00);
							if (!bVar3) goto LAB_029c1f64;
						}
						if (ABS(UStack_c0.m_Point.y - expected) < fVar10) {
							bVar7 = true;
							*y = UStack_c0.m_Point.y;
							fVar10 = ABS(UStack_c0.m_Point.y - expected);
						}
					}
		LAB_029c1f64:
					uVar1 = (uint)pUVar4.Length;
					uVar6 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
					pUVar9 = pUVar9 + 1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			return bVar7;
		}
		LAB_029c1fb4:
		ThrowNullReferenceException();
	}

	private bool RingClear(Vector3 c, float r, float expected, float s, Vector3 fwd)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		uint uVar5;
		Courtwork_FX_BurnoutFX_o *__this_00;
		UnityEngine_Object_o *exists;
		UnityEngine_Rigidbody_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_Transform_o *parent;
		MethodInfo *in_x2;
		long lVar6;
		UnityEngine_Collider_array *results;
		UnityEngine_Object_o *exists_00;
		bool bVar7;
		uint uVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o xz;
		UnityEngine_Vector3_o point0;
		UnityEngine_Vector3_o point1;
		float fStack_ac;
		float fStack_a8;
		float fStack_a4;

		bVar7 = false;
		bVar3 = false;
		bVar2 = false;
		bVar1 = false;
		uVar8 = 0xffffffff;
		fStack_a4 = 0.0;
		do {
			fVar11 = 0.0;
			if (-1 < (int)uVar8) {
				fVar11 = r + 2.2;
			}
			fVar10 = ((float)(int)uVar8 / 16.0) * 3.1415927;
			fVar12 = 0.0;
			if (-1 < (int)uVar8) {
				fVar12 = fVar10 + fVar10;
			}
			__this_00 = func_0x05c33a10(fVar12,&fStack_a8,&fStack_ac);
			fVar11 = fVar11 * s;
			fVar10 = c.x + fStack_ac * fVar11;
			fVar12 = c.z + fStack_a8 * fVar11;
			xz.y = c.y + fVar11 * 0.0;
			xz.x = fVar10;
			xz.z = fVar12;
			bVar4 = Courtwork_FX_BurnoutFX.FloorAt(__this_00,xz,expected,s,&fStack_a4,in_x2);
			fVar11 = fStack_a4;
			if ((!bVar4) || (s * 0.25 < ABS(fStack_a4 - expected))) {
				return bVar7;
			}
			if (!bVar1) {
				if (*(int *)&Courtwork_FX_BurnoutFX_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			results = *(UnityEngine_Collider_array **) &Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[2].offset;
			if (!bVar2) {
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			in_x2 = 0x1;
			point0.y = s * 0.35 + fVar11;
			point1.y = s * 1.5 + fVar11;
			point0.x = fVar10;
			point0.z = fVar12;
			point1.x = fVar10;
			point1.z = fVar12;
			uVar5 = UnityEngine_Physics.OverlapCapsuleNonAlloc(point0,point1,s * 0.4,results,-1,1);
			if (0 < (int)uVar5) {
				uVar9 = 0;
				do {
					lVar6 = *(long *)&Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets[2].offset;
					if (lVar6 == 0) goto LAB_029c22b8;
					exists_00 = *(UnityEngine_Object_o **)(lVar6 + uVar9 * 8 + 0x20);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					bVar4 = UnityEngine_Object.op_Implicit(exists_00);
					if (bVar4) {
						if (exists_00 == null) goto LAB_029c22b8;
						exists =  UnityEngine_Collider.get_attachedRigidbody(exists_00);
						bVar4 = UnityEngine_Object.op_Implicit(exists);
						if (bVar4) {
							__this_01 = UnityEngine_Collider.get_attachedRigidbody(exists_00);
							if (__this_01 == null) goto LAB_029c22b8;
							bVar4 = UnityEngine_Rigidbody.get_isKinematic(__this_01);
							if (!bVar4) goto LAB_029c2264;
						}
						__this_02 = UnityEngine_Component.get_transform(exists_00);
						parent = UnityEngine_Component.get_transform(this);
						if (__this_02 == null) {
		LAB_029c22b8:
							ThrowNullReferenceException();
						}
						in_x2 = 0x0;
						bVar4 = UnityEngine_Transform.IsChildOf(__this_02,parent);
						if (!bVar4) {
							return bVar7;
						}
					}
		LAB_029c2264:
					uVar9 = uVar9 + 1;
				} while (uVar5 != uVar9);
			}
			uVar8 = uVar8 + 1;
			bVar7 = 0xf < uVar8;
			if (uVar8 == 0x10) {
				return true;
			}
		} while( true );
	}

	private static float Smooth01(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static float EaseOutBack(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		fVar1 = fVar1 + -1.0;
		return fVar1 * fVar1 * 1.70158 + fVar1 * fVar1 * fVar1 * 2.70158 + 1.0;
	}

	private static float EaseOutCubic(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		fVar1 = 1.0 - fVar1;
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		System_Collections_Generic_List_Vector3__o *__this_00;
		System_Collections_Generic_List_Color__o *__this_01;
		System_Collections_Generic_List_Vector2__o *pSVar2;
		System_Collections_Generic_List_float__o *__this_02;
		System_Collections_Generic_List_int__o *__this_03;
		UnityEngine_Vector3_array *pUVar3;
		System_Int32_array *pSVar4;
		System_Single_array *pSVar5;
		UnityEngine_Transform_array *pUVar6;
		UnityEngine_Renderer_array *pUVar7;
		UnityEngine_ParticleSystem_array *pUVar8;
		System_Collections_Generic_List_ParticleSystem__o *__this_04;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<Vector3>_TypeInfo,method);
		System_Collections_Generic_List<Vector3>.ctor(__this_00,0x800, Method_System_Collections_Generic_List<Vector3>__ctor__);
		this.sVerts = __this_00;
		func_0x02614f88(&this.sVerts,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<Color>_TypeInfo);
		System_Collections_Generic_List<Color>.ctor(__this_01,0x800, Method_System_Collections_Generic_List<Color>__ctor__);
		this.sCols = __this_01;
		func_0x02614f88(&this.sCols,__this_01);
		pSVar2 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar2,0x800, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.sUv = pSVar2;
		func_0x02614f88(&this.sUv,pSVar2);
		pSVar2 =  func_0x02615454(System_Collections_Generic_List<Vector2>_TypeInfo);
		System_Collections_Generic_List<Vector2>.ctor(pSVar2,0x800, Method_System_Collections_Generic_List<Vector2>__ctor__);
		this.sHeat = pSVar2;
		func_0x02614f88(&this.sHeat,pSVar2);
		__this_02 =  func_0x02615454(System_Collections_Generic_List<float>_TypeInfo);
		System_Collections_Generic_List<float>.ctor(__this_02,0x800, Method_System_Collections_Generic_List<float>__ctor__);
		this.sBirth = __this_02;
		func_0x02614f88(&this.sBirth,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_List<int>_TypeInfo);
		System_Collections_Generic_List<int>.ctor(__this_03,0x1800, Method_System_Collections_Generic_List<int>__ctor__);
		this.sTris = __this_03;
		func_0x02614f88(&this.sTris,__this_03);
		pUVar3 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
		this.lastPos = pUVar3;
		func_0x02614f88();
		pUVar3 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
		this.lastDir = pUVar3;
		func_0x02614f88();
		pSVar4 = func_0x02614ff8(int___TypeInfo,4);
		this.lastPair = pSVar4;
		func_0x02614f88();
		pSVar5 = func_0x02614ff8(float___TypeInfo,4);
		this.lastV = pSVar5;
		func_0x02614f88();
		pIVar1 = UnityEngine_Transform___TypeInfo;
		this.destroyWhenDone = true;
		this.circleRadius = 1.2;
		this.dropHeight = 9.5;
		this.rimHeight = 3.05;
		this.circleDistance = 2.6;
		pUVar6 = func_0x02614ff8(pIVar1,2);
		this.steerPivots = pUVar6;
		func_0x02614f88();
		pUVar6 = func_0x02614ff8(UnityEngine_Transform___TypeInfo,4);
		this.wheels = pUVar6;
		func_0x02614f88();
		pUVar7 = func_0x02614ff8(UnityEngine_Renderer___TypeInfo,0);
		this.carRenderers = pUVar7;
		func_0x02614f88();
		pUVar7 = func_0x02614ff8(UnityEngine_Renderer___TypeInfo,2);
		this.beams = pUVar7;
		func_0x02614f88();
		pUVar8 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.allSystems = pUVar8;
		func_0x02614f88(&this.allSystems,pUVar8);
		pUVar8 =  func_0x02614ff8(UnityEngine_ParticleSystem___TypeInfo,0);
		this.pins = pUVar8;
		func_0x02614f88(&this.pins,pUVar8);
		pSVar4 = func_0x02614ff8(int___TypeInfo,0);
		this.pinKinds = pSVar4;
		func_0x02614f88(&this.pinKinds,pSVar4);
		__this_04 =  func_0x02615454(System_Collections_Generic_List<ParticleSystem>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_04,0x20, Method_System_Collections_Generic_List<ParticleSystem>__ctor__);
		this.running = __this_04;
		func_0x02614f88(&this.running,__this_04);
		this.exitClimb = 1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		uint uVar1;
		Il2CppClass *pIVar2;

		pIVar2 = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
		if (pIVar2 != null) {
			uVar1 = *(uint *)&pIVar2.namespaze;
			if (uVar1 != 0) {
				(pIVar2.byval_arg).data = (void *)0xbf4ccccd;
				(pIVar2.byval_arg).bits = 0x3fa66666;
				if (uVar1 != 1) {
					*(undefined4 *)((long)&(pIVar2.this_arg).data + 4) = 0x3fa66666;
					*(undefined8 *)&(pIVar2.byval_arg).field_0xc = 0x3f4ccccd;
					if (2 < uVar1) {
						*(undefined8 *)&(pIVar2.this_arg).bits = 0xbf4ccccd;
						*(undefined4 *)&pIVar2.element_class = 0xbfa66666;
						if (uVar1 != 3) {
							*(undefined8 *)((long)&pIVar2.element_class + 4) = 0x3f4ccccd;
							*(undefined4 *)((long)&pIVar2.castClass + 4) = 0xbfa66666;
							Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
							if (iRam00000000065d2fc8 != 0) {
								func_0x027089a0(1L << ((ulong)Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)Courtwork_FX_BurnoutFX_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
							}
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

