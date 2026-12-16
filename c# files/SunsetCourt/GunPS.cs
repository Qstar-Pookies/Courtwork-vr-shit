// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class GunPS // TypeDefIndex: 2146
{
	// Methods

	public static ParticleSystem Make(string name, Material m, int max, float gravity, ParticleSystemRenderMode mode, Transform parent)
	{
		bool bVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		SunsetCourt_GunFx_c *method_00;
		UnityEngine_ParticleSystem_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_170;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_150;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_130;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_110;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_f0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_d0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_b0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_88;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_68;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_60;
		UnityEngine_ParticleSystem_MainModule_o UStack_58;

		UStack_68.m_ParticleSystem = 0x0;
		UStack_60.m_ParticleSystem = 0x0;
		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(parent,null);
			if (!bVar1) {
				method_00 = SunsetCourt_GunFx_TypeInfo;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				parent = SunsetCourt_GunFx.get_Root(method_00);
			}
			if (__this_00 != null) {
				UnityEngine_Transform.SetParent(__this_00,parent,false);
				__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
				if (__this_01 != null) {
					UnityEngine_ParticleSystem.Stop(__this_01,true,0);
					UStack_58 = UnityEngine_ParticleSystem.get_main(__this_01);
					UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_58,false);
					UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_58,true);
					UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_58,5.0);
					UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_58,1);
					UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_58,max);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_88,gravity);
					UStack_b0.m_CurveMin = UStack_88.m_CurveMin;
					UStack_b0.m_Mode = UStack_88.m_Mode;
					UStack_b0.m_CurveMultiplier = UStack_88.m_CurveMultiplier;
					UStack_b0.m_ConstantMin = UStack_88.m_ConstantMin;
					UStack_b0.m_ConstantMax = UStack_88.m_ConstantMax;
					UStack_b0.m_CurveMax = UStack_88.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_gravityModifier(&UStack_58,&UStack_b0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_d0,1.0);
					UStack_f0.m_CurveMin = UStack_d0.m_CurveMin;
					UStack_f0.m_Mode = UStack_d0.m_Mode;
					UStack_f0.m_CurveMultiplier = UStack_d0.m_CurveMultiplier;
					UStack_f0.m_ConstantMin = UStack_d0.m_ConstantMin;
					UStack_f0.m_ConstantMax = UStack_d0.m_ConstantMax;
					UStack_f0.m_CurveMax = UStack_d0.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_58,&UStack_f0);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_110,0.0);
					UStack_130.m_CurveMin = UStack_110.m_CurveMin;
					UStack_130.m_Mode = UStack_110.m_Mode;
					UStack_130.m_CurveMultiplier = UStack_110.m_CurveMultiplier;
					UStack_130.m_ConstantMin = UStack_110.m_ConstantMin;
					UStack_130.m_ConstantMax = UStack_110.m_ConstantMax;
					UStack_130.m_CurveMax = UStack_110.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_58,&UStack_130);
					UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_150,0.05);
					UStack_170.m_CurveMin = UStack_150.m_CurveMin;
					UStack_170.m_Mode = UStack_150.m_Mode;
					UStack_170.m_CurveMultiplier = UStack_150.m_CurveMultiplier;
					UStack_170.m_ConstantMin = UStack_150.m_ConstantMin;
					UStack_170.m_ConstantMax = UStack_150.m_ConstantMax;
					UStack_170.m_CurveMax = UStack_150.m_CurveMax;
					UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_58,&UStack_170);
					UStack_60 = UnityEngine_ParticleSystem.get_emission(__this_01);
					UnityEngine_ParticleSystem_EmissionModule.set_enabled(&UStack_60,false);
					UStack_68 = UnityEngine_ParticleSystem.get_shape(__this_01);
					UnityEngine_ParticleSystem_ShapeModule.set_enabled(&UStack_68,false);
					__this_02 =  UnityEngine_GameObject.GetComponent<__Canon>(this, Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
					if (__this_02 != null) {
						UnityEngine_Renderer.set_sharedMaterial(__this_02,m);
						UnityEngine_ParticleSystemRenderer.set_renderMode(__this_02,mode);
						UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
						UnityEngine_Renderer.set_receiveShadows(__this_02,false);
						UnityEngine_ParticleSystem.Play(__this_01);
						return __this_01;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

