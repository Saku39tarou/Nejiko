using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TitleController : MonoBehaviour
{
	[SerializeField] TextMeshProUGUI highScoreText;

	private void Start()
	{
		//ハイスコアを表示
		highScoreText.text = "HIgh Score :" + PlayerPrefs.GetInt("HighScore") + "m";
	}
	public void OnStartButtonClicked()
   {
		SceneManager.LoadScene("Main");
	}
}
