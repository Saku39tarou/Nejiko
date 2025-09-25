using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
	[SerializeField] NejikoController nejiko;
	[SerializeField] TextMeshProUGUI scoreText;
	[SerializeField] LifePanel lifePanel;

	private void Update()
	{
		//スコアを更新
		int score = CalcScore();
		scoreText.text = "Score :" + score + "m";

		//ライフパネルを更新
		lifePanel.UpdateLife(nejiko.Life());

		//ねじこのライフが０になったらゲームオーバー
		if(nejiko.Life() <=0)
		{
			//これ以降のUpdateは止める
			enabled = false;

			//ハイスコアを更新
			if(PlayerPrefs.GetInt("HighScore")<score)
			{
				PlayerPrefs.SetInt("HighScore", score);
			}

			//2秒後にReturnToTitleを呼び出す
			Invoke("ReturnToTitle", 2.0f);//※Invoke動作が遅い呼び出し速度
		}
	}

	int CalcScore()
	{
		//ねじこの走行距離をスコアとする
		return (int)nejiko.transform.position.z;
	}

	void ReturnToTitle()
	{
		//タイトルシーンに切り替え
		SceneManager.LoadScene("Title");
	}
}
