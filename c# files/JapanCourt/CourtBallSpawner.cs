// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class CourtBallSpawner.<>c // TypeDefIndex: 1849
{
	// Fields
	public static readonly CourtBallSpawner.<>c <>9; // 0x0
	public static Predicate<Rigidbody> <>9__11_0; // 0x8
	public static Predicate<Rigidbody> <>9__15_0; // 0x10
	public static Predicate<Rigidbody> <>9__15_1; // 0x18
	public static Predicate<Rigidbody> <>9__19_0; // 0x20

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(JapanCourt_CourtBallSpawner_<>c_TypeInfo);
		System_Object.ctor(this);
		JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <get_BallCount>b__11_0(Rigidbody b)
	{
		bool bVar1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (b == null) {
			bVar1 = true;
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = b.m_CachedPtr == 0;
		}
		return bVar1;
	}

	internal bool <SpawnBallAt>b__15_0(Rigidbody b)
	{
		bool bVar1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (b == null) {
			bVar1 = true;
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = b.m_CachedPtr == 0;
		}
		return bVar1;
	}

	internal bool <SpawnBallAt>b__15_1(Rigidbody b)
	{
		bool bVar1;

		if (b != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(b);
			return (bool)((bVar1 ^ 0xffU) & 1);
		}
		ThrowNullReferenceException();
	}

	internal bool <get_Balls>b__19_0(Rigidbody b)
	{
		bool bVar1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (b == null) {
			bVar1 = true;
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = b.m_CachedPtr == 0;
		}
		return bVar1;
	}
}

// Namespace: JapanCourt
public class CourtBallSpawner : MonoBehaviour // TypeDefIndex: 1850
{
	// Fields
	public GameObject ballPrefab; // 0x20
	[Tooltip("Half-size (local X, Z) of the spawn rectangle. Court lines are at 7.5 x 14.")]
	public Vector2 halfExtents; // 0x28
	[Tooltip("Height above the court surface that balls appear at.")]
	public float spawnHeight; // 0x30
	public float ballRadius; // 0x34
	public int startCount; // 0x38
	public int maxBalls; // 0x3C
	[Tooltip("At the cap, a new ball replaces the oldest one instead of being refused.")]
	public bool recycleOldest; // 0x40
	[Tooltip("Balls outside this area are sent back to the court.")]
	public PlayAreaBoundary playArea; // 0x48
	[Tooltip("Balls below this height (relative to the court) are sent back.")]
	public float killDepth; // 0x50
	private readonly List<Rigidbody> balls; // 0x58
	public static Func<Rigidbody, bool> MayRespawn; // 0x0
	private readonly Dictionary<Rigidbody, float> stuck; // 0x60

	// Properties
	public int BallCount { get; }
	public IReadOnlyList<Rigidbody> Balls { get; }

	// Methods

	public int get_BallCount()
	{
		uint uVar1;
		JapanCourt_CourtBallSpawner___c_c *pJVar2;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;

		__this_00 = this.balls;
		if (*(int *)&JapanCourt_CourtBallSpawner_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_CourtBallSpawner_<>c_TypeInfo,method);
		}
		__this_01 = *(System_Predicate_T__o **) &JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.offset;
		pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
		if (__this_01 == null) {
			object = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
			__this_01 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_01,object, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<get_BallCount>b__11_0__, 0x0);
			pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
			*(System_Predicate_T__o **)&JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
			pJVar2 =  func_0x02614f88(&pJVar2.interfaceOffsets.offset,__this_01);
		}
		if (__this_00 != null) {
			uVar1 = System_Collections_Generic_List<__Canon>.RemoveAll(__this_00,__this_01, 0x0);
			pJVar2 = (ulong)uVar1;
			if (this.balls != null) {
				return this.balls._size;
			}
		}
		ThrowNullReferenceException(pJVar2);
	}

	private void Start()
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *pUVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		UnityEngine_Vector3_o UVar5;
		int iStack_44;

		iStack_44 = 0;
		if (0 < this.startCount) {
			bVar1 = false;
			do {
				__this_00 = UnityEngine_Component.get_transform(this);
				if (__this_00 == null) goto LAB_02794aa8;
				UVar5.y = this.spawnHeight;
				UVar5.x = ((float)iStack_44 + (float)(this.startCount + -1) * -0.5) * 0.6;
				UVar5.z = -2.5;
				UVar5 = UnityEngine_Transform.TransformPoint(__this_00,UVar5);
				pUVar3 =  JapanCourt_CourtBallSpawner.SpawnBallAt(this,UVar5,method_00);
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Inequality(pUVar3,null);
				if (bVar2) {
					if (pUVar3 == null) {
		LAB_02794aa8:
						ThrowNullReferenceException();
					}
					pUVar3 =  UnityEngine_Component.get_gameObject(pUVar3);
					pSVar4 = System_Int32.ToString((int)&iStack_44);
					pSVar4 = System_String.Concat("HouseBall",pSVar4);
					if (pUVar3 == null) goto LAB_02794aa8;
					UnityEngine_Object.set_name(pUVar3,pSVar4);
				}
				iStack_44 = iStack_44 + 1;
			} while (iStack_44 < this.startCount);
		}
		return;
	}

	public Rigidbody SpawnBall()
	{
		int iVar1;
		JapanCourt_CourtBallSpawner___c_c *pJVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		uint uVar5;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *parent;
		UnityEngine_Rigidbody_array *pUVar6;
		UnityEngine_Object_o *pUVar7;
		System_Collections_Generic_List_Rigidbody__o *pSVar8;
		UnityEngine_GameObject_o *pUVar9;
		Il2CppClass *pIVar10;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;
		UnityEngine_Vector3_o position;
		UnityEngine_Quaternion_o rotation;

		position = JapanCourt_CourtBallSpawner.RandomPoint(this,method);
		pUVar7 = this.ballPrefab;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar4) {
			return 0x0;
		}
		pSVar8 = this.balls;
		if (*(int *)&JapanCourt_CourtBallSpawner_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar10 == null) {
			object = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
			pIVar10 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
			System_Predicate<__Canon>.ctor(pIVar10,object, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<SpawnBallAt>b__15_0__, 0x0);
			pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
			JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].interfaceType = pIVar10;
			func_0x02614f88(pJVar2.interfaceOffsets + 1,pIVar10);
		}
		if (pSVar8 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(pSVar8,pIVar10, 0x0);
			pSVar8 = this.balls;
			if (pSVar8 != null) {
				while( true ) {
					iVar1 = this.maxBalls;
					if (iVar1 < 2) {
						iVar1 = 1;
					}
					if (pSVar8._size < iVar1) break;
					if (this.recycleOldest == false) {
						return 0x0;
					}
					__this_01 = *(System_Predicate_T__o **) &JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].offset;
					if (__this_01 == null) {
						pIVar10 = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
						__this_01 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
						System_Predicate<__Canon>.ctor(__this_01,pIVar10, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<SpawnBallAt>b__15_1__, 0x0);
						pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
						*(System_Predicate_T__o **) &JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].offset = __this_01;
						func_0x02614f88(&pJVar2.interfaceOffsets[1].offset,__this_01);
					}
					uVar5 = System_Collections_Generic_List<__Canon>.FindIndex(pSVar8,__this_01, 0x0);
					if (this.balls == null) goto LAB_02794cfc;
					uVar5 = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
					__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(this.balls,uVar5, 0x0);
					if ((this.balls == null) || (System_Collections_Generic_List<__Canon>.RemoveAt(this.balls,uVar5, 0x0), __this_00 == null)) goto LAB_02794cfc;
					pUVar7 =  UnityEngine_Component.get_gameObject(__this_00);
					UnityEngine_Object.Destroy(pUVar7);
					pSVar8 = this.balls;
					if (pSVar8 == null) goto LAB_02794cfc;
				}
				pUVar9 = this.ballPrefab;
				rotation = UnityEngine_Random.get_rotation();
				parent = UnityEngine_Component.get_transform(this);
				pUVar9 =  UnityEngine_Object.Instantiate<__Canon>(pUVar9,position,rotation,parent, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if (pUVar9 != null) {
					pUVar7 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
					bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
					pMVar3 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
					if (!bVar4) {
						return pUVar7;
					}
					pSVar8 = this.balls;
					if (pSVar8 != null) {
						pUVar6 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pUVar6 != null) {
							uVar5 = pSVar8._size;
							if ((uint)pUVar6.Length <= uVar5) {
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8,pUVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								return pUVar7;
							}
							pSVar8._size = uVar5 + 1;
							if (uVar5 < (uint)pUVar6.Length) {
								pUVar6[(int)uVar5] = pUVar7;
								func_0x02614f88(pUVar6.m_Items + (int)uVar5,pUVar7);
								return pUVar7;
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02794cfc:
		ThrowNullReferenceException();
	}

	public Rigidbody SpawnBallAt(Vector3 position)
	{
		int iVar1;
		JapanCourt_CourtBallSpawner___c_c *pJVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		uint uVar5;
		UnityEngine_Component_o *__this_00;
		UnityEngine_Transform_o *parent;
		MethodInfo *extraout_x1;
		UnityEngine_Rigidbody_array *pUVar6;
		UnityEngine_Object_o *pUVar7;
		System_Collections_Generic_List_Rigidbody__o *pSVar8;
		UnityEngine_GameObject_o *pUVar9;
		Il2CppClass *pIVar10;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;
		UnityEngine_Quaternion_o rotation;

		pUVar7 = this.ballPrefab;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(pUVar7,null);
		if (bVar4) {
			return 0x0;
		}
		pSVar8 = this.balls;
		if (*(int *)&JapanCourt_CourtBallSpawner_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar10 == null) {
			object = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
			pIVar10 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
			System_Predicate<__Canon>.ctor(pIVar10,object, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<SpawnBallAt>b__15_0__, 0x0);
			pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
			JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].interfaceType = pIVar10;
			func_0x02614f88(pJVar2.interfaceOffsets + 1,pIVar10);
		}
		if (pSVar8 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(pSVar8,pIVar10, 0x0);
			pSVar8 = this.balls;
			if (pSVar8 != null) {
				while( true ) {
					iVar1 = this.maxBalls;
					if (iVar1 < 2) {
						iVar1 = 1;
					}
					if (pSVar8._size < iVar1) break;
					if (this.recycleOldest == false) {
						return 0x0;
					}
					__this_01 = *(System_Predicate_T__o **) &JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].offset;
					if (__this_01 == null) {
						pIVar10 = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
						__this_01 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
						System_Predicate<__Canon>.ctor(__this_01,pIVar10, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<SpawnBallAt>b__15_1__, 0x0);
						pJVar2 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
						*(System_Predicate_T__o **) &JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[1].offset = __this_01;
						func_0x02614f88(&pJVar2.interfaceOffsets[1].offset,__this_01);
					}
					uVar5 = System_Collections_Generic_List<__Canon>.FindIndex(pSVar8,__this_01, 0x0);
					if (this.balls == null) goto LAB_02794cfc;
					uVar5 = uVar5 & ((int)uVar5 >> 0x1f ^ 0xffffffffU);
					__this_00 =  System_Collections_Generic_List<__Canon>.get_Item(this.balls,uVar5, 0x0);
					if ((this.balls == null) || (System_Collections_Generic_List<__Canon>.RemoveAt(this.balls,uVar5, 0x0), __this_00 == null)) goto LAB_02794cfc;
					pUVar7 =  UnityEngine_Component.get_gameObject(__this_00);
					UnityEngine_Object.Destroy(pUVar7);
					pSVar8 = this.balls;
					if (pSVar8 == null) goto LAB_02794cfc;
				}
				pUVar9 = this.ballPrefab;
				rotation = UnityEngine_Random.get_rotation();
				parent = UnityEngine_Component.get_transform(this);
				pUVar9 =  UnityEngine_Object.Instantiate<__Canon>(pUVar9,position,rotation,parent, Method_UnityEngine_Object_Instantiate<GameObject>__);
				if (pUVar9 != null) {
					pUVar7 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_GetComponent<Rigidbody>__);
					bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
					pMVar3 = Method_System_Collections_Generic_List<Rigidbody>_Add__;
					if (!bVar4) {
						return pUVar7;
					}
					pSVar8 = this.balls;
					if (pSVar8 != null) {
						pUVar6 = pSVar8._items;
						pSVar8._version = pSVar8._version + 1;
						if (pUVar6 != null) {
							uVar5 = pSVar8._size;
							if ((uint)pUVar6.Length <= uVar5) {
								System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8,pUVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								return pUVar7;
							}
							pSVar8._size = uVar5 + 1;
							if (uVar5 < (uint)pUVar6.Length) {
								pUVar6[(int)uVar5] = pUVar7;
								func_0x02614f88(pUVar6.m_Items + (int)uVar5,pUVar7);
								return pUVar7;
							}
							ThrowIndexOutOfRangeException();
						}
					}
				}
			}
		}
		LAB_02794cfc:
		ThrowNullReferenceException();
	}

	public Vector3 RandomPoint()
	{
		undefined1 auVar1 [12];
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *pUVar4;
		int iVar5;
		float fVar6;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		float fVar7;

		bVar2 = false;
		iVar5 = 0x14;
		do {
			fVar6 = (this.halfExtents).x;
			UVar10.x = UnityEngine_Random.Range(-fVar6,fVar6);
			fVar6 = (this.halfExtents).y;
			fVar8 = this.spawnHeight;
			fVar6 = UnityEngine_Random.Range(-fVar6,fVar6);
			pUVar4 = UnityEngine_Component.get_transform(this);
			if (pUVar4 == null) goto LAB_02794f8c;
			UVar10.y = fVar8;
			UVar10.z = fVar6;
			UVar10 = UnityEngine_Transform.TransformPoint(pUVar4,UVar10);
			fVar7 = UVar10.z;
			fVar8 = UVar10.y;
			fVar6 = UVar10.x;
			fVar9 = this.ballRadius;
			if (!bVar2) {
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			bVar3 = UnityEngine_Physics.CheckSphere(UVar10,fVar9 * 1.5,-1,1);
			if (!bVar3) goto LAB_02794f64;
			iVar5 = iVar5 + -1;
		} while (iVar5 != 0);
		pUVar4 = UnityEngine_Component.get_transform(this);
		if (pUVar4 != null) {
			auVar1._4_8_ = 0;
			auVar1._0_4_ = this.spawnHeight;
			UVar10 = UnityEngine_Transform.TransformPoint(pUVar4,(UnityEngine_Vector3_o)(auVar1 << 0x20));
			fVar7 = UVar10.z;
			fVar8 = UVar10.y;
			fVar6 = UVar10.x;
		LAB_02794f64:
			UVar11.y = fVar8;
			UVar11.x = fVar6;
			UVar11.z = fVar7;
			return UVar11;
		}
		LAB_02794f8c:
		ThrowNullReferenceException();
	}

	public void Forget(Rigidbody rb)
	{
		int index;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		MethodInfo_35D55F4 *method_00;

		__this_00 = this.balls;
		if (__this_00 != null) {
			method_00 = 0x0;
			index = FUN_0332e630(__this_00._items,rb,0,__this_00._size, *(undefined8 *) (*(long *)(*(long *)(*(long *)(Method_System_Collections_Generic_List<Rigidbody>_Remove__ + 0x38) + 0xa8) + 0x38) + 0x110));
			if (-1 < index) {
				System_Collections_Generic_List<__Canon>.RemoveAt(__this_00,index,method_00);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public IReadOnlyList<Rigidbody> get_Balls()
	{
		JapanCourt_CourtBallSpawner___c_c *pJVar1;
		MethodInfo *extraout_x1;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		Il2CppClass *__this_01;
		Il2CppClass *object;

		__this_00 = this.balls;
		if (*(int *)&JapanCourt_CourtBallSpawner_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_CourtBallSpawner_<>c_TypeInfo,method);
		}
		__this_01 = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[2].interfaceType;
		if (__this_01 == null) {
			object = JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets.interfaceType;
			__this_01 = func_0x02615454(System_Predicate<Rigidbody>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_01,object, (longlong)Method_JapanCourt_CourtBallSpawner_<>c_<get_Balls>b__19_0__, 0x0);
			pJVar1 = JapanCourt_CourtBallSpawner_<>c_TypeInfo;
			JapanCourt_CourtBallSpawner_<>c_TypeInfo.interfaceOffsets[2].interfaceType = __this_01;
			func_0x02614f88(pJVar1.interfaceOffsets + 2,__this_01);
		}
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(__this_00,__this_01, 0x0);
			return this.balls;
		}
		ThrowNullReferenceException();
	}

	public bool OutOfPlay(Vector3 p)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *method_00;
		JapanCourt_PlayAreaBoundary_o *x;
		float fVar2;
		UnityEngine_Vector3_o UVar3;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar3 = UnityEngine_Transform.get_position(__this_00);
			fVar2 = UVar3.y - this.killDepth;
			if (p.y < fVar2) {
				bVar1 = true;
			}
			else {
				x = this.playArea;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(fVar2,UVar3.y,UVar3.z);
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (this.playArea == null) goto LAB_027951b0;
					bVar1 = JapanCourt_PlayAreaBoundary.Contains(this.playArea,p,method_00);
					bVar1 = !bVar1;
				}
				else {
					bVar1 = false;
				}
			}
			return bVar1;
		}
		LAB_027951b0:
		ThrowNullReferenceException();
	}

	public bool IsInsideCourt(Vector3 world, float margin = 0)
	{
		bool bVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar2;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar2 = UnityEngine_Transform.InverseTransformPoint(__this_00,world);
			if (ABS(UVar2.x) <= (this.halfExtents).x + margin) {
				bVar1 = ABS(UVar2.z) <= (this.halfExtents).y + margin;
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		ThrowNullReferenceException();
	}

	public void Respawn(Rigidbody rb)
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		long lVar3;
		UnityEngine_Vector3_o value;

		if (rb != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(rb);
			method_00 = extraout_x1;
			if (!bVar1) {
				UnityEngine_Rigidbody.set_linearVelocity(rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
				UnityEngine_Rigidbody.set_angularVelocity(rb,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
				method_00 = extraout_x1_00;
			}
			value = JapanCourt_CourtBallSpawner.RandomPoint(this,method_00);
			UnityEngine_Rigidbody.set_position(rb,value);
			pUVar2 = UnityEngine_Component.get_transform(rb);
			if (pUVar2 != null) {
				if (pUVar2 == null) {
					ThrowNullReferenceException(0,0);
				}
				lVar3 = pUVar2.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar2,0);
				}
				if (pcRam00000000063ba2f8 == (code *)0x0) {
					pcRam00000000063ba2f8 = (code *)func_0x02614fa0(&UNK_011b1162 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				(*pcRam00000000063ba2f8)(lVar3,&stack0xffffffffffffffd4);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void FixedUpdate()
	{
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		UnityEngine_Object_o *x;
		ulong uVar3;
		MethodInfo *method_00;
		Il2CppClass *pIVar4;
		int index;
		float dt;

		dt = UnityEngine_Time.get_fixedDeltaTime();
		__this_00 = this.balls;
		if (__this_00 != null) {
			index = 0;
			bVar1 = false;
			do {
				if (__this_00._size <= index) {
					return;
				}
				x =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				method_00 = 0x0;
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if (bVar2) {
		LAB_02795490:
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
		LAB_027954a4:
						if (this.stuck == null) break;
						System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.stuck, x,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>_Remove__);
					}
				}
				else {
					if (x == null) break;
					bVar2 = UnityEngine_Rigidbody.get_isKinematic(x);
					if (bVar2) goto LAB_02795490;
					pIVar4 = JapanCourt_CourtBallSpawner_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar4 != null) {
						method_00 = *(MethodInfo **)&(pIVar4.byval_arg).bits;
						uVar3 = (*(code *)pIVar4.namespaze)(pIVar4.element_class,x);
						if ((uVar3 & 1) != 0) goto LAB_027954f0;
						goto LAB_027954a4;
					}
		LAB_027954f0:
					bVar2 = JapanCourt_CourtBallSpawner.NeedsReset(this,x,dt,method_00);
					if (bVar2) {
						JapanCourt_CourtBallSpawner.Respawn(this,x,method_00);
					}
				}
				__this_00 = this.balls;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	public bool NeedsReset(Rigidbody rb, float dt)
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_Rigidbody__float__o *__this_00;
		UnityEngine_Transform_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x0;
		MethodInfo *method_01;
		MethodInfo *method_02;
		JapanCourt_PlayAreaBoundary_o *x;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o p;
		UnityEngine_Vector3_o UVar4;
		float fStack_54;

		fStack_54 = 0.0;
		if (rb == null) goto LAB_02795750;
		p = UnityEngine_Rigidbody.get_position(rb);
		bVar1 = JapanCourt_CourtBallSpawner.OutOfPlay(this,p,method_01);
		if (bVar1) {
			__this_00 = this.stuck;
		joined_r0x0279574c:
			if (__this_00 == null) {
		LAB_02795750:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<__Canon,_float>.Remove(__this_00, rb,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>_Remove__);
			bVar1 = true;
		}
		else {
			UVar4 = UnityEngine_Rigidbody.get_linearVelocity(rb);
			if (0.12 <= UVar4.z * UVar4.z + UVar4.x * UVar4.x + UVar4.y * UVar4.y) goto LAB_027956bc;
			__this_01 = UnityEngine_Component.get_transform(this);
			if (__this_01 == null) goto LAB_02795750;
			UVar4 = UnityEngine_Transform.get_position(__this_01);
			x = this.playArea;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UVar4.x,UVar4.y,UVar4.z);
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			method_00 = (ulong)bVar1;
			if (bVar1) {
				if (this.playArea == null) goto LAB_02795750;
				fVar2 = JapanCourt_PlayAreaBoundary.DistanceToEdge(this.playArea,p,method_02);
				fVar3 = 1.5;
				method_00 = extraout_x0;
				if (0.6 <= fVar2) goto LAB_02795690;
		LAB_027956f8:
				if (this.stuck == null) goto LAB_02795750;
				System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(this.stuck, rb,&fStack_54,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>_TryGetValue__);
				__this_00 = this.stuck;
				fStack_54 = fStack_54 + dt;
				if (fVar3 <= fStack_54) goto joined_r0x0279574c;
				if (__this_00 == null) goto LAB_02795750;
				System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(__this_00, rb,fStack_54,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>_set_Item__);
			}
			else {
		LAB_02795690:
				if (UVar4.y + 3.2 < p.y) {
					bVar1 = JapanCourt_CourtBallSpawner.NearPlayerFloor(p,method_00);
					fVar3 = 4.0;
					if (!bVar1) goto LAB_027956f8;
				}
		LAB_027956bc:
				if (this.stuck == null) goto LAB_02795750;
				System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.stuck, rb,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>_Remove__);
			}
			bVar1 = false;
		}
		return bVar1;
	}

	private static bool NearPlayerFloor(Vector3 p)
	{
		bool bVar1;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *this;
		float fVar2;
		float fVar3;
		UnityEngine_Vector3_o UVar4;

		x = UnityEngine_Camera.get_main();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			bVar1 = false;
		}
		else {
			UVar4 = UnityEngine_Transform.get_position(this);
			bVar1 = false;
			if ((p.y < UVar4.y + 0.6) && (UVar4.y + -1.7 + -0.6 < p.y)) {
				fVar2 = p.x - UVar4.x;
				fVar3 = p.z - UVar4.z;
				bVar1 = fVar2 * fVar2 + fVar3 * fVar3 < 225.0;
			}
		}
		return bVar1;
	}

	private void OnDrawGizmos()
	{
		undefined1 auVar1 [12];
		UnityEngine_Transform_o *__this_00;
		float fVar2;
		float fVar3;
		UnityEngine_Color_o value;
		UnityEngine_Vector3_o size;
		UnityEngine_Matrix4x4_o UStack_90;
		UnityEngine_Matrix4x4_o UStack_50;

		value.b = 0.1;
		value.a = 0.9;
		value.r = 1.0;
		value.g = 0.55;
		UnityEngine_Gizmos.set_color(value);
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UnityEngine_Transform.get_localToWorldMatrix(&UStack_50,__this_00);
			UStack_90.m20 = UStack_50.m20;
			UStack_90.m30 = UStack_50.m30;
			UStack_90.m00 = UStack_50.m00;
			UStack_90.m10 = UStack_50.m10;
			UStack_90.m21 = UStack_50.m21;
			UStack_90.m31 = UStack_50.m31;
			UStack_90.m01 = UStack_50.m01;
			UStack_90.m11 = UStack_50.m11;
			UStack_90.m22 = UStack_50.m22;
			UStack_90.m32 = UStack_50.m32;
			UStack_90.m02 = UStack_50.m02;
			UStack_90.m12 = UStack_50.m12;
			UStack_90.m23 = UStack_50.m23;
			UStack_90.m33 = UStack_50.m33;
			UStack_90.m03 = UStack_50.m03;
			UStack_90.m13 = UStack_50.m13;
			UnityEngine_Gizmos.set_matrix(&UStack_90);
			fVar3 = (this.halfExtents).y;
			size.y = this.spawnHeight;
			fVar2 = (this.halfExtents).x;
			size.x = fVar2 + fVar2;
			size.z = fVar3 + fVar3;
			auVar1._4_8_ = 0;
			auVar1._0_4_ = size.y * 0.5;
			UnityEngine_Gizmos.DrawWireCube((UnityEngine_Vector3_o)(auVar1 << 0x20),size);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Rigidbody__c *pSVar1;
		System_Collections_Generic_List_Rigidbody__o *__this_00;
		System_Collections_Generic_Dictionary_Rigidbody__float__o *__this_01;
		MethodInfo *extraout_x1;

		pSVar1 = System_Collections_Generic_List<Rigidbody>_TypeInfo;
		(this.halfExtents).x = 7.0;
		(this.halfExtents).y = 13.5;
		this.spawnHeight = 0.6;
		this.ballRadius = 0.12;
		this.startCount = 3;
		this.maxBalls = 0xc;
		this.killDepth = 5.0;
		__this_00 = func_0x02615454(pSVar1,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<Rigidbody>__ctor__);
		this.balls = __this_00;
		func_0x02614f88(&this.balls,__this_00);
		__this_01 =  func_0x02615454(System_Collections_Generic_Dictionary<Rigidbody,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<Rigidbody,_float>__ctor__);
		this.stuck = __this_01;
		func_0x02614f88(&this.stuck,__this_01);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

