// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Courtwork.FX
public static class HoopFxSpawner // TypeDefIndex: 2697
{
	// Methods

	public static IHoopFX Spawn(GameObject prefab, Vector3 rimCenter, Quaternion facing, float scale = 1)
	{
		bool bVar1;
		System___Canon_o *pSVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		Courtwork_FX_IHoopFX_o *pCVar3;
		undefined8 *puVar4;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		Courtwork_FX_IHoopFX_c *pCVar6;
		ulong uVar7;
		int *piVar8;
		float fVar9;
		UnityEngine_Vector3_o value;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(prefab,null);
		if (bVar1) {
			return 0x0;
		}
		if (prefab != null) {
			pSVar2 = UnityEngine_GameObject.GetComponent<__Canon>(prefab, Method_UnityEngine_GameObject_GetComponent<IHoopFX>__);
			if (pSVar2 == null) {
				return 0x0;
			}
			this =  UnityEngine_Object.Instantiate<__Canon>(prefab,rimCenter,facing, Method_UnityEngine_Object_Instantiate<GameObject>__);
			if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
				pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar9 = 0.01;
				if (0.01 <= scale) {
					fVar9 = scale;
				}
				value.z = fVar9 * *(float *)((long)&pIVar5[1].interfaceType + 4);
				value.y = fVar9 * *(float *)&pIVar5[1].interfaceType;
				value.x = fVar9 * *(float *)&pIVar5.field_0xc;
				UnityEngine_Transform.set_localScale(__this_00,value);
				pCVar3 =  UnityEngine_GameObject.GetComponent<__Canon>(this, Method_UnityEngine_GameObject_GetComponent<IHoopFX>__);
				if (pCVar3 != null) {
					pCVar6 = pCVar3.klass;
					uVar7 = (ulong)*(ushort *)&pCVar6.field_0x126;
					if (uVar7 != 0) {
						piVar8 = (int *)(*(long *)&pCVar6.field_0x90 + 8);
						do {
							if (*(Courtwork_FX_IHoopFX_c **)(piVar8 + -2) == Courtwork_FX_IHoopFX_TypeInfo) {
								puVar4 = (undefined8 *)((long)pCVar6.vtable + (long)*piVar8 * 0x10 + -8);
								goto LAB_029c86a4;
							}
							uVar7 = uVar7 - 1;
							piVar8 = piVar8 + 4;
						} while (uVar7 != 0);
					}
					puVar4 = (undefined8 *)func_0x0265150c(pCVar3,Courtwork_FX_IHoopFX_TypeInfo,0);
		LAB_029c86a4:
					(*(code *)*puVar4)(pCVar3,puVar4[1]);
					return pCVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}
}

