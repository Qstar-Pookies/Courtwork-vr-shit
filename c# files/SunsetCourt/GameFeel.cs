// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
[CreateAssetMenu(menuName = "Courtwork/Game Feel", fileName = "GameFeel")]
public class GameFeel : ScriptableObject // TypeDefIndex: 2013
{
	// Fields
	[Header("Ball")]
	[Tooltip("(real) Size 7 ball: 0.567-0.650 kg; the regulation model weighs 623.7 g. (2026-12-12 Gym Class ball physics: 0.6 kg, GC's Rigidbody mass.)")]
	public float ballMass; // 0x18
	[Tooltip("(real) Sphere drag coefficient ~0.47-0.54, Courtwork's old quadratic air model. 0 = off; Gym Class uses Unity's linear ballLinearDrag instead.")]
	public float dragCoefficient; // 0x1C
	[Tooltip("1 = physically based spin lift (Magnus). 0 = off (Gym Class: the ball does not curve from spin).")]
	public float magnus; // 0x20
	[Tooltip("(real) The ball's own bounce (its collider's bounciness; the court floor uses it, the rim, glass and walls have their own). FIBA: let go with its BOTTOM 1.80 m up, a ball rebounds to 1.20-1.40 m measured to its TOP. 0.78 (2026-12-04 remake, measured in the Physics Lab drop tower: 1.80 m → about 1.30 m); the old 0.84 came from treating both heights as the same point and rebounded 1.47 m, too lively. VRHand.Dribble reads it, so dribbles still come back to the hand. 2026-12-12: 0.58, the Gym Class ball's bounciness. 2026-12-13: back to 0.78 (the 0.58 + Average combine left a dead ball: 1.8 m drop → 0.35 m, dribbles died at the knee).")]
	public float courtRestitution; // 0x24
	[Tooltip("Top spin rate (rad/s).")]
	public float maxAngularVelocity; // 0x28
	[Tooltip("(2026-12-12 Gym Class ball physics) Unity linear velocity damping on the ball, GC's Rigidbody drag. GC = 0.24. Replaces the old quadratic dragCoefficient model; the shot solver models it too.")]
	public float ballLinearDrag; // 0x2C
	[Tooltip("(2026-12-12 Gym Class ball physics) Unity angular velocity damping on the ball, GC's Rigidbody angular drag. GC = 0.1.")]
	public float ballAngularDrag; // 0x30
	[Tooltip("(2026-12-12 Gym Class ball physics) ON = solid-sphere inertia (2/5 m r², like GC's ball); OFF = hollow shell (2/3), Courtwork's old realism model.")]
	public bool ballSolidInertia; // 0x34
	[Tooltip("(2026-12-14 gameplay overhaul) Every floor landing is the real ball impact (Basketball.ApplyImpact): the same bounce at any speed (the engine gave none under 2 m/s) and friction that works with the spin. OFF = the engine's bounce.")]
	public bool realFloorBounce; // 0x35
	[Tooltip("(real-ish) Rubber ball on a hardwood or concrete court: sliding friction at a bounce.")]
	public float courtFriction; // 0x38
	[Tooltip("(2026-12-14) Ball on a hand or forearm: bounce in the hand's own frame (blocks, tips, slaps).")]
	public float handBounce; // 0x3C
	[Tooltip("(2026-12-14) Ball on a hand: sliding friction (how much a swipe across the ball spins it and drags it along).")]
	public float handFriction; // 0x40
	[Tooltip("(2026-12-14) Hands hit loose balls by sweeping their real path each physics step (Basketball.HandSweep): no ball passes through a fast hand, and a block leaves with the hand's own speed. OFF = only the engine's contacts.")]
	public bool handSweep; // 0x44
	[Tooltip("(2026-12-14, the rules board: "Stealing or stripping the basketball from another player is prohibited") ON = a ball in another player's hands can be squeezed away or swiped loose anywhere. OFF = it can't, except a swat on a ball raised up for a shot (a block).")]
	public bool allowStrips; // 0x45
	[Tooltip("(2026-12-14) A dribble leaves the hand rolling with the body's own speed (the fingers roll it as they push), so a moving dribble keeps up with you instead of losing speed to the floor at every bounce. The hand's own push on top of that is untouched.")]
	public bool dribbleBodyRoll; // 0x46
	[Header("Rim help (0 = pure physics, 1 = the old forgiving rim)")]
	[Range(0, 1)]
	public float rimHelp; // 0x48
	[Header("Shooting")]
	[Tooltip("Multiplier on raw hand speed (controllers have no weight to push against).")]
	public float throwBoost; // 0x4C
	[Tooltip("Extra strength on every throw. 2026-12-01: recalibrated with the new release (it measures the push at its peak, so the same arm motion reads ~20% faster than the old averaged fit); Editor ShotTest picks the value that keeps the old average ball speed: 1.01, was 1.21). 2026-12-02: 1.06, the user's ask for a little more power (~5% faster ball for the same arm).")]
	public float throwStrength; // 0x50
	[Tooltip("Hand speed (m/s) above which letting go throws; slower drops.")]
	public float throwMinSpeed; // 0x54
	[Range(0, 1)]
	[Tooltip("Most a perfect-form jumper's speed is evened toward the speed that reaches the rim (old: 0.6).")]
	public float shotTouch; // 0x58
	[Range(0, 1)]
	[Tooltip("Random wobble on sloppy shots (old: 1). 0 = the same motion always gives the same shot.")]
	public float shotRandomness; // 0x5C
	[Tooltip("Extra backspin per rad/s of wrist snap.")]
	public float wristSpin; // 0x60
	[Range(0, 1)]
	[Tooltip("Layups (2026-11-28): how much of a close release's extra power is soaked up (1 = it always leaves at the speed that reaches the hoop on its own arc, 0 = raw).")]
	public float layupTouch; // 0x64
	[Range(0, 1)]
	[Tooltip("Layups: how much a short close release is lifted toward the speed that reaches the hoop.")]
	public float layupLift; // 0x68
	[Header("Finishing at the rim (layups, finger rolls, floaters; 2026-12-01, see FinishRelease)")]
	[Tooltip("Flat distance (m) from a rim inside which a release is fully a finish.")]
	public float finishNear; // 0x6C
	[Tooltip("Flat distance (m) past which a release is a jump shot again (it fades in between).")]
	public float finishFar; // 0x70
	[Tooltip("A finishing push (relative to your body) up to this speed (m/s) leaves at its real speed: no boost.")]
	public float finishSoftUpTo; // 0x74
	[Tooltip("From this push speed (m/s) on, each extra m/s of a finishing push gets the full throw boost (power finishes, floaters); it builds up smoothly from finishSoftUpTo.")]
	public float finishFullFrom; // 0x78
	[Tooltip("Most side spin (rad/s, before the spin boost) a finish can take off the fingers: english off the glass.")]
	public float finishSideSpin; // 0x7C
	[Tooltip("(real-ish) Ball on tempered glass: sliding friction. Spin grips the glass with this.")]
	public float glassFriction; // 0x80
	[Tooltip("(real-ish) Ball on the painted steel ring: sliding friction.")]
	public float rimFriction; // 0x84
	[Header("Softer rim and glass (2026-12-03, the user's ask: smoother layups)")]
	[Range(0.2, 1)]
	[Tooltip("Times each rim's own bounce (steel 0.5 → 0.35 at 0.7). Lower = the ball dies on the rim more.")]
	public float rimBounce; // 0x88
	[Range(0.2, 1)]
	[Tooltip("Times the backboard's own bounce (glass 0.56 → 0.41 at 0.73). Lower = softer kiss off the glass.")]
	public float glassBounce; // 0x8C
	[Tooltip("A touch slower than this (m/s straight into the rim or glass) is softened further: layups, finger rolls and rolls round the ring.")]
	public float softTouchSpeed; // 0x90
	[Range(0.3, 1)]
	[Tooltip("Extra bounce multiplier for the slowest touch (it fades to 1 at softTouchSpeed).")]
	public float softTouchBounce; // 0x94
	[Header("Shooting · release (2026-12-01 realism overhaul, see VRHand.Throw)")]
	[Range(0, 1)]
	[Tooltip("Share of the wrist snap's own speed at the ball's centre that goes into the shot. The ball sits in front of the palm, so a flick moves it faster than the controller (real: all of it). 0 = only the controller's speed, as before 2026-12-01.")]
	public float wristFlickCarry; // 0x98
	[Tooltip("Extra upward speed (m/s) for shots released in the air. 0 = pure physics (the same arm motion gives the same shot on the ground and in the air). Before 2026-12-01 a measuring mismatch gave airborne shots about 0.45 here.")]
	public float airShotLift; // 0x9C
	[Header("Grabbing / catching / stealing (palm point to ball centre, m; the ball's own radius is 0.12)")]
	[Tooltip("Squeezing the grip near a ball (old: 0.46).")]
	public float grabRadius; // 0xA0
	[Tooltip("Grip already closed, a ball flying into the hand (old: 0.40).")]
	public float catchRadius; // 0xA4
	[Tooltip("Your own dribble coming back up: how close to your palm (m) a squeeze or half-squeeze takes it. 0.3 = a ball in or right beside the hand (0.4 and up reads as a magnet, 0.24 made catches slip through).")]
	public float dribbleCatchRadius; // 0xA8
	[Tooltip("While airborne (old: 0.48).")]
	public float airCatchRadius; // 0xAC
	[Tooltip("Reach for snatching a ball out of another player's hand.")]
	public float stealRadius; // 0xB0
	[Header("Dribbling")]
	[Tooltip("Downward hand speed (m/s) at release that makes it a dribble.")]
	public float dribblePushSpeed; // 0xB4
	[Tooltip("1 = the ball leaves at your hand's speed.")]
	public float dribbleReturnBoost; // 0xB8
	[Tooltip("Sideways speed (m/s) toward the other hand that makes it a crossover.")]
	public float crossoverSpeed; // 0xBC
	[Tooltip("(2026-12-14 control rework) Pat the ball with an open hand to keep dribbling; a still hand cushions it. OFF = an open hand only bats it.")]
	public bool touchDribble; // 0xC0
	[Tooltip("Controller push speed × this = the ball's speed, for pushes harder than the bounce needs (a controller has no weight).")]
	public float dribblePushGain; // 0xC4
	[Tooltip("A push this fast (m/s) or faster brings the ball all the way back up to where you pushed it from.")]
	public float dribbleFullPush; // 0xC8
	[Range(0.3, 1)]
	[Tooltip("The softest push brings it back up to this share of that height.")]
	public float dribbleSoftReturn; // 0xCC
	[Header("Dunking")]
	public bool dunkAssist; // 0xD0
	public float dunkRadius; // 0xD4
	[Range(0, 1)]
	[Tooltip("How much a dunk is steered to the rim centre (old: 1). Lower = you have to be over the rim.")]
	public float dunkSteer; // 0xD8
	[Tooltip("Bringing the held ball down faster than this (m/s) onto the outer part of the ring jars it out of your hand.")]
	public float rimClangSpeed; // 0xDC
	[Header("Shooting · moving jump shots (airborne only; scales the hand's own push, never the body's speed)")]
	[Tooltip("Power on the hand's push when you shoot while drifting toward the hoop (0.95 = 5% less: your run already carries the ball).")]
	public float airShotForward; // 0xE0
	[Tooltip("Shooting while drifting away from the hoop (fadeaway): 1.05 = 5% more.")]
	public float airShotBackward; // 0xE4
	[Tooltip("Shooting while drifting to your left.")]
	public float airShotLeft; // 0xE8
	[Tooltip("Shooting while drifting to your right.")]
	public float airShotRight; // 0xEC
	[Tooltip("Body speed (m/s) below which nothing changes (a straight-up jump shot stays at 100%).")]
	public float airShotMinSpeed; // 0xF0
	[Tooltip("Body speed (m/s) at which the full multiplier applies; slower drifts get part of it (4.1 = top sprint speed).")]
	public float airShotFullSpeed; // 0xF4
	[Range(0, 0.3)]
	[Tooltip("Hard cap on the change, either way (0.1 = never below 0.9× or above 1.1×).")]
	public float airShotMaxAdjust; // 0xF8
	[Header("Movement · speeds (m/s before the game's ×1.42 boost; stick = walk → jog, trigger = sprint)")]
	[Tooltip("Stick half way: ×1.42 = 1.42 m/s, a normal walk.")]
	public float walkSpeed; // 0xFC
	[Tooltip("Stick all the way: ×1.42 = 2.5 m/s (the old full-stick speed).")]
	public float jogSpeed; // 0x100
	[Tooltip("Either trigger held: ×1.42 = 4.1 m/s.")]
	public float sprintSpeed; // 0x104
	[Range(0.3, 1)]
	[Tooltip("Backpedalling, as a fraction of the forward speed.")]
	public float backwardSpeedScale; // 0x108
	[Range(0.3, 1)]
	[Tooltip("Side-shuffling (defence), as a fraction of the forward speed. Diagonals blend smoothly and are never faster than straight ahead.")]
	public float sidewaysSpeedScale; // 0x10C
	[Header("Movement · ground feel")]
	[Tooltip("Speeding up from a standstill (m/s²).")]
	public float acceleration; // 0x110
	[Range(0.2, 1)]
	[Tooltip("Share of that acceleration left near top speed: the first steps are quick, the last bit of speed builds up (≈0.25 s to a jog, ≈0.4 s to a sprint).")]
	public float accelerationAtTopSpeed; // 0x114
	[Tooltip("Stick let go: steady slowing (m/s²).")]
	public float groundDeceleration; // 0x118
	[Tooltip("Stick let go: extra slowing per m/s of speed (1/s). Together (MoveTest 2026-12-04): a sprint slides ≈0.47 m, a jog ≈0.19 m, a walk ≈0.07 m.")]
	public float groundFriction; // 0x11C
	[Tooltip("A stop never slides further than this (m), however fast you were going.")]
	public float maxStoppingDistance; // 0x120
	[Tooltip("Traction (m/s²) when you push against your run or cut sideways: how hard the shoes grip the floor.")]
	public float cutBraking; // 0x124
	[Range(0, 1)]
	[Tooltip("How much harder a full reversal is than a sideways cut (0 = the same; 1 = reversing brakes at half the traction). Only a run you are facing pays it: a defensive slide or a backpedal reverses at full traction.")]
	public float directionChangeResistance; // 0x128
	[Header("Movement · weight (2026-12-01)")]
	[Range(0.3, 1)]
	[Tooltip("Share of the cut traction left at full sprint speed: the faster you run, the longer a hard cut takes (your weight carries on). 1 = the same at any speed.")]
	public float sprintTraction; // 0x12C
	[Tooltip("After landing, speeding up is softened for this long (s) while the legs take the landing. Stopping and cutting are not affected.")]
	public float landingRecovery; // 0x130
	[Range(0.2, 1)]
	[Tooltip("Share of the acceleration available the moment you land (it builds back to all of it over landingRecovery).")]
	public float landingAccel; // 0x134
	[Header("Movement · air")]
	[Range(0, 1)]
	[Tooltip("Steering in the air, as a fraction of the ground acceleration (0.12 × 17 ≈ 2.0 m/s² since 2026-12-04; was 0.09 × 14 ≈ 1.3). The take-off sets where a jump goes; letting go of the stick keeps your momentum.")]
	public float airControl; // 0x138
	[Tooltip("Steering in the air never takes you faster than your take-off speed or this (m/s).")]
	public float airDriftSpeed; // 0x13C
	[Header("Jumping")]
	public float gravity; // 0x140
	[Tooltip("Full jump height (m): 1.27 m = 50 in, the user's vertical ("make the vertical 50 inches", 2026-12-04, after the game-wide remake had tried the 2023 footage's 30 in / 0.70 s, Art/Reference/GC2023_REFERENCE.md §3.1). Every A/X jump (click, squat at full depth, running, fadeaway, straight off a landing) reaches this. History: 30 in = 0.762 with g×1.2682 (12-04 remake, a few hours), 50 in (12-04 morning), 48 in = 1.2192 (12-03), 45 in = 1.143 (12-02), 40 in = 1.016 (12-01).")]
	public float jumpHeight; // 0x144
	[Tooltip("Retired 2026-12-04 (the user's ask: a double tap must not hop). Kept so old assets load.")]
	public float hopHeight; // 0x148
	[Tooltip("Retired 2026-12-04 with the hop.")]
	public float hopSpeed; // 0x14C
	[Range(0.6, 1.5)]
	[Tooltip("Gravity on the player while airborne (× real). 1.0416667 with the 50 in jump: airtime 0.997 s, take-off 5.10 m/s (the user's 12-04 rule: the 48 in jump's airtime kept). The 12-04 remake briefly used 1.2682 for the 2023 footage's 30 in / 0.70 s. Change jumpHeight and this together: airtime = 2·√(2h / g·scale), scale = 8·h / (T²·g).")]
	public float jumpGravityScale; // 0x150
	[Header("Jumping · arcade arc (2026-12-11, the user's NBA Street Vol. 2 brief: 50 in, 1.1-1.2 s airtime)")]
	[Tooltip("On: jumps follow the three-part arc below (JumpArc) instead of one constant gravity. The peak is still exactly jumpHeight; jumpGravityScale is then unused for jumps (falls off ledges keep real gravity).")]
	public bool arcadeArc; // 0x154
	[Tooltip("Gravity (m/s², down) while rising fast: the explosive take-off slows hard.")]
	public float arcRiseGravity; // 0x158
	[Tooltip("Gravity near the top, while the body moves slower than the band below either way: the hang.")]
	public float arcHangGravity; // 0x15C
	[Tooltip("Gravity on the way down past the hang: a quick, solid fall.")]
	public float arcFallGravity; // 0x160
	[Tooltip("Speed (m/s) at which the hang starts (going up) and ends (coming down), for a full jump. 1.4 with the numbers above: 0.18 m of hang for 0.51 s, airtime 1.13 s.")]
	public float arcHangBand; // 0x164
	[Header("Jumping · take-off and landing (2026-12-01)")]
	[Tooltip("A jump from a standstill with the stick pushed goes that way this fast (m/s): the legs push you back for a fadeaway, sideways to contest. Straight up with the stick let go.")]
	public float takeoffPush; // 0x168
	[Range(0.8, 1)]
	[Tooltip("A jump pushed fully back or sideways reaches this share of the height. 1 since 2026-12-04: every jump is the full vertical (jumpHeight; was 0.94).")]
	public float directionalJumpHeight; // 0x16C
	[Range(0.6, 1)]
	[Tooltip("Share of the run's speed kept through a running take-off (the last step brakes a little as it turns the run into lift).")]
	public float runningTakeoffKeep; // 0x170
	[Tooltip("On the ground at least this long (s) after landing before the next jump.")]
	public float landSettle; // 0x174
	[Range(0.6, 1)]
	[Tooltip("A jump straight off a landing reaches this share of the height; full again after rejumpRecover. 1 since 2026-12-04: every jump is the full vertical (jumpHeight; was 0.85).")]
	public float quickRejump; // 0x178
	[Tooltip("Seconds on the ground after a landing until a jump reaches its full height again.")]
	public float rejumpRecover; // 0x17C
	[Tooltip("Retired 2026-12-04 with the double-tap hop. Kept so old assets load.")]
	public float hopPushLimit; // 0x180
	[Header("Body animation (CourtworkAvatar legs, everyone's copy; 2026-12-01)")]
	[Tooltip("Half the gap between the feet standing (m, at 1.6 m eye height): an athletic stance.")]
	public float stanceHalfWidth; // 0x184
	[Tooltip("Half the gap between the feet in a crouched defensive stance (m).")]
	public float defenseHalfWidth; // 0x188
	[Tooltip("How far the hips trail or lead the head per m/s² of speeding up or braking (m): the body leans into a start and back into a stop.")]
	public float leanPerAccel; // 0x18C
	[Tooltip("Most the hips trail or lead the head (m).")]
	public float maxLean; // 0x190
	[Tooltip("Most the hips turn toward the run away from where the chest faces (degrees); the spine takes the twist.")]
	public float hipTwistMax; // 0x194
	[Tooltip("Steps per second at a walk (1.42 m/s), a jog (2.5 m/s) and a sprint (4.1 m/s), at 1.6 m eye height.")]
	public Vector3 cadence; // 0x198
	private static GameFeel current; // 0x0

	// Properties
	public static GameFeel I { get; }

	// Methods

	public float HoopBounce(bool rim, float e, float into)
	{
		long lVar1;
		float fVar2;
		float fVar3;

		lVar1 = 0x88;
		if (!rim) {
			lVar1 = 0x8c;
		}
		fVar3 = 0.1;
		if (0.1 <= this.softTouchSpeed) {
			fVar3 = this.softTouchSpeed;
		}
		fVar3 = into / fVar3;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = 1.0, fVar3 <= 1.0)) {
			fVar2 = fVar3;
		}
		return *(float *)((long)&this.klass + lVar1) * e * (this.softTouchBounce + (1.0 - this.softTouchBounce) * fVar2);
	}

	public static GameFeel get_I()
	{
		bool bVar1;
		Il2CppClass *pIVar2;

		if (SunsetCourt_GameFeel_TypeInfo.interfaceOffsets.interfaceType == null) {
			pIVar2 =  UnityEngine_Resources.Load<__Canon>("GameFeel", Method_UnityEngine_Resources_Load<GameFeel>__);
			SunsetCourt_GameFeel_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			func_0x02614f88(SunsetCourt_GameFeel_TypeInfo.interfaceOffsets,pIVar2);
			pIVar2 = SunsetCourt_GameFeel_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(pIVar2,null);
			if (bVar1) {
				pIVar2 =  UnityEngine_ScriptableObject.CreateInstance<__Canon>( Method_UnityEngine_ScriptableObject_CreateInstance<GameFeel>__);
				SunsetCourt_GameFeel_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
				func_0x02614f88(SunsetCourt_GameFeel_TypeInfo.interfaceOffsets,pIVar2);
			}
		}
		return SunsetCourt_GameFeel_TypeInfo.interfaceOffsets.interfaceType;
	}

	public void ApplyTo(VRHand h)
	{
		if (h != null) {
			h.grabRadius = this.grabRadius;
			h.catchRadius = this.catchRadius;
			h.dribbleCatchRadius = this.dribbleCatchRadius;
			h.airCatchRadius = this.airCatchRadius;
			h.dribblePushSpeed = this.dribblePushSpeed;
			h.dribbleReturnBoost = this.dribbleReturnBoost;
			h.crossoverSpeed = this.crossoverSpeed;
			h.throwMinSpeed = this.throwMinSpeed;
			h.throwBoost = this.throwBoost;
			h.wristSpin = this.wristSpin;
			h.flickCarry = this.wristFlickCarry;
			h.dunkAssist = this.dunkAssist;
			h.dunkRadius = this.dunkRadius;
			return;
		}
		ThrowNullReferenceException();
	}

	public void ApplyTo(VRPlayerRig r)
	{
		if (r != null) {
			r.walkSpeed = this.walkSpeed;
			r.sprintSpeed = this.sprintSpeed;
			r.acceleration = this.acceleration;
			r.airControl = this.airControl;
			r.gravity = this.gravity;
			r.jumpHeight = this.jumpHeight;
			return;
		}
		ThrowNullReferenceException();
	}

	public void ApplyTo(Basketball b, Rigidbody rb, Collider col)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		System___Canon_o *__this_00;
		long lVar3;
		undefined8 uVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		if (b != null) {
			b.dragCoefficient = this.dragCoefficient;
			b.magnus = this.magnus;
			if (rb != null) {
				UnityEngine_Rigidbody.set_mass(rb,this.ballMass);
				UnityEngine_Rigidbody.set_linearDamping(rb,this.ballLinearDrag);
				UnityEngine_Rigidbody.set_angularDamping(rb,this.ballAngularDrag);
				UnityEngine_Rigidbody.set_maxAngularVelocity(rb,this.maxAngularVelocity);
				UnityEngine_Rigidbody.set_collisionDetectionMode(rb,2);
				if (col != null) {
					x = UnityEngine_Collider.get_sharedMaterial(col);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						x = func_0x02615454(UnityEngine_PhysicsMaterial_TypeInfo);
						UnityEngine_PhysicsMaterial.ctor(x,"Basketball_Runtime");
						if (x == null) goto LAB_02a0806c;
						UnityEngine_PhysicsMaterial.set_bounciness(x,this.courtRestitution);
						UnityEngine_PhysicsMaterial.set_dynamicFriction(x,0.85);
						UnityEngine_PhysicsMaterial.set_staticFriction(x,1.0);
						UnityEngine_PhysicsMaterial.set_bounceCombine(x,3);
						UnityEngine_PhysicsMaterial.set_frictionCombine(x,1);
						UnityEngine_Collider.set_sharedMaterial(col,x);
					}
					else if (x == null) goto LAB_02a0806c;
					fVar5 = UnityEngine_PhysicsMaterial.get_bounciness(x);
					fVar7 = ABS(this.courtRestitution);
					fVar6 = ABS(fVar5);
					if (ABS(fVar5) <= fVar7) {
						fVar6 = fVar7;
					}
					fVar8 = *(float *)((long)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType + 4);
					fVar7 = fVar6 * 1e-06;
					if (fVar6 * 1e-06 <= fVar8) {
						fVar7 = fVar8;
					}
					if ((ABS(this.courtRestitution - fVar5) < fVar7) && (iVar2 = UnityEngine_PhysicsMaterial.get_bounceCombine(x), iVar2 == 3)) {
						return;
					}
					__this_00 = UnityEngine_Object.Instantiate<__Canon>(x,  Method_UnityEngine_Object_Instantiate<PhysicsMaterial>__);
					if (__this_00 != null) {
						UnityEngine_PhysicsMaterial.set_bounciness(__this_00,this.courtRestitution);
						UnityEngine_PhysicsMaterial.set_bounceCombine(__this_00,3);
						if (col == null) {
							ThrowNullReferenceException(0,__this_00,0);
						}
						lVar3 = col.m_CachedPtr;
						if (lVar3 == 0) {
							FUN_05931ee8(col,0);
						}
						uVar4 = 0;
						if (__this_00 != null) {
							uVar4 = *(undefined8 *)&__this_00.field_0x10;
						}
						if (pcRam00000000063bc2f0 == (code *)0x0) {
							pcRam00000000063bc2f0 = (code *)func_0x02614fa0(&UNK_0114d4fc /* constant table: int[] {1953066581, 1735279993, 778399337, 1819045699} */);
						}
						(*pcRam00000000063bc2f0)(lVar3,uVar4);
						return;
					}
				}
			}
		}
		LAB_02a0806c:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.ballSolidInertia = true;
		this.realFloorBounce = true;
		this.ballLinearDrag = 0.24;
		this.ballAngularDrag = 0.1;
		this.courtRestitution = 0.78;
		this.maxAngularVelocity = 60.0;
		this.courtFriction = 0.55;
		this.handBounce = 0.45;
		this.throwStrength = 1.06;
		this.throwMinSpeed = 1.0;
		this.rimHelp = 0.25;
		this.throwBoost = 1.2;
		this.layupLift = 0.3;
		this.finishNear = 2.1;
		this.wristSpin = 0.9;
		this.layupTouch = 0.85;
		this.finishFullFrom = 4.5;
		this.finishSideSpin = 14.0;
		this.finishFar = 2.8;
		this.finishSoftUpTo = 2.0;
		this.rimBounce = 0.7;
		this.glassBounce = 0.73;
		this.glassFriction = 0.5;
		this.rimFriction = 0.4;
		this.wristFlickCarry = 0.2;
		this.softTouchSpeed = 3.2;
		this.softTouchBounce = 0.72;
		this.hopSpeed = 3.4;
		this.jumpGravityScale = 1.0416667;
		this.dribbleCatchRadius = 0.3;
		this.airCatchRadius = 0.34;
		this.grabRadius = 0.34;
		this.catchRadius = 0.27;
		this.dribbleReturnBoost = 1.0;
		this.crossoverSpeed = 0.8;
		this.stealRadius = 0.25;
		this.dribblePushSpeed = 0.55;
		this.dribblePushGain = 1.37;
		this.dribbleFullPush = 1.6;
		this.airShotBackward = 1.05;
		this.airShotLeft = 1.05;
		this.rimClangSpeed = 2.5;
		this.airShotForward = 0.95;
		this.airShotFullSpeed = 4.1;
		this.airShotMaxAdjust = 0.1;
		this.airShotRight = 1.05;
		this.airShotMinSpeed = 0.4;
		this.sprintSpeed = 2.9;
		this.backwardSpeedScale = 0.7;
		this.walkSpeed = 1.0;
		this.jogSpeed = 1.75;
		this.ballMass = 0.6;
		this.accelerationAtTopSpeed = 0.6;
		this.groundDeceleration = 13.0;
		this.sidewaysSpeedScale = 0.85;
		this.acceleration = 17.0;
		this.cutBraking = 25.0;
		this.directionChangeResistance = 0.25;
		this.groundFriction = 1.8;
		this.maxStoppingDistance = 0.55;
		this.handFriction = 0.6;
		this.landingAccel = 0.7;
		this.airControl = 0.12;
		this.sprintTraction = 0.85;
		this.landingRecovery = 0.12;
		this.jumpHeight = 1.27;
		this.hopHeight = 0.36;
		this.airDriftSpeed = 1.4;
		this.gravity = -9.81;
		this.handSweep = true;
		this.arcFallGravity = 14.0;
		this.arcHangBand = 1.4;
		this.arcRiseGravity = 13.0;
		this.arcHangGravity = 5.5;
		this.dribbleSoftReturn = 0.75;
		this.runningTakeoffKeep = 0.95;
		this.landSettle = 0.15;
		this.takeoffPush = 1.3;
		this.directionalJumpHeight = 1.0;
		this.dribbleBodyRoll = true;
		this.hopPushLimit = 2.6;
		this.stanceHalfWidth = 0.125;
		this.quickRejump = 1.0;
		this.rejumpRecover = 0.45;
		this.touchDribble = true;
		this.dunkRadius = 0.3;
		this.dunkAssist = true;
		this.maxLean = 0.09;
		this.hipTwistMax = 50.0;
		this.defenseHalfWidth = 0.19;
		this.leanPerAccel = 0.007;
		this.arcadeArc = true;
		(this.cadence).x = 1.85;
		(this.cadence).y = 2.55;
		(this.cadence).z = 3.05;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Object.ctor(this);
		if (pcRam00000000063b9d28 == (code *)0x0) {
			pcRam00000000063b9d28 = (code *)func_0x02614fa0(&UNK_0114c5a7 /* constant table: int[] {1953066581, 1735279993, 778399337, 1769104211} */);
		}
		(*pcRam00000000063b9d28)(this);
		return;
	}
}

