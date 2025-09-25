using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class StageGenerator : MonoBehaviour
{
	const int StageChipSize = 30;

	int currentChipIndex;

	[SerializeField] Transform character;
	[SerializeField] GameObject[] stageChips;
	[SerializeField] int startChipIndex;
	[SerializeField] int preInstantiate;
	[SerializeField] List<GameObject> generatedStageList = new List<GameObject>();

	private void Start()
	{
		currentChipIndex = startChipIndex - 1;
		UpdateStage(preInstantiate);
	}

	private void Update()
	{
		//キャラクターの位置から現在のステージチップのインデックスを計算
		int charaPositionIndex = (int)(character.position.z / StageChipSize);

		//次のステージチップに入ったらステージの更新処理を行う
		if(charaPositionIndex + preInstantiate>currentChipIndex)
		{
			UpdateStage(charaPositionIndex + preInstantiate);
		}
	}

	//指定のIndexまでのステージチップを生成して、管理化に置く
	void UpdateStage(int toChipIndex)
	{
		if (toChipIndex <= currentChipIndex) return;

		//指定のステージチップまでを作成
		for(int i= currentChipIndex + 1; i <= toChipIndex; i++)
		{
			GameObject stageObject = GenerateStage(i);

			//生成したステージチップを管理リストに追加
			generatedStageList.Add(stageObject);
		}

		//ステージ保持上限内になるまで古いステージを削除
		while (generatedStageList.Count > preInstantiate + 2) Destroy01destStage();

		currentChipIndex = toChipIndex;
	}

	//指定のインデックス位置にStageオブジェクトをランダムに生成
	GameObject GenerateStage(int chipIndex)
	{
		int nextStageChip = Random.Range(0, stageChips.Length);

		GameObject stageObject = (GameObject)Instantiate(
			stageChips[nextStageChip],
			new Vector3(0, 0, chipIndex * StageChipSize),
			Quaternion.identity
			);
		return stageObject;
	}
	
	//一番古いステージを削除
	void Destroy01destStage()
	{
		GameObject oldStage = generatedStageList[0];
		generatedStageList.RemoveAt(0);
		Destroy(oldStage);
	}
}

