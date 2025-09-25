using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifePanel : MonoBehaviour
{
	[SerializeField] GameObject[] icons;

	//ライフに応じてスプライトを出しわける
	public void UpdateLife(int life)
	{
		for(int i=0; i< icons.Length; i++)
		{
			if (i < life) icons[i].SetActive(true);
			else icons[i].SetActive(false);
		}
	}
}
