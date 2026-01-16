using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class BgmManager : MonoBehaviour
{
    public static BgmManager Instance;
    private int BgmSelect;

    [Header("BGM ¸®½ºÆ®")]
    public AudioClip TitleBgm1;
    public AudioClip TitleBgm2;
    public AudioClip TitleBgm3;
    public AudioClip TitleBgm4;
    public AudioClip IngameBgm;
    public AudioClip Boss1Bgm;


    private AudioSource source;

    
    // Start is called before the first frame update
    void Start()
    {
        BgmSelect = Random.Range(1, 5);
        if(BgmSelect == 1)
        {
            PlayIfNotPlaying(TitleBgm1);
        }
        else if(BgmSelect == 2)
        {
            PlayIfNotPlaying(TitleBgm2);

        }
        else if(BgmSelect == 3)
        {
            PlayIfNotPlaying(TitleBgm3);
        }
        else
        {
            PlayIfNotPlaying(TitleBgm4);
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            source = GetComponent<AudioSource>();
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        switch (scene.name)
        {
            case "Title":
                BgmSelect = Random.Range(1, 5);
                if (BgmSelect == 1)
                {
                    PlayIfNotPlaying(TitleBgm1);
                }
                else if (BgmSelect == 2)
                {
                    PlayIfNotPlaying(TitleBgm2);

                }
                else if (BgmSelect == 3)
                {
                    PlayIfNotPlaying(TitleBgm3);
                }
                else
                {
                    PlayIfNotPlaying(TitleBgm4);
                }

                break;
            case "InGame2":
                PlayIfNotPlaying(IngameBgm);
                break;

            case "Boss1":
                PlayIfNotPlaying(Boss1Bgm);
                break;
            default:
                break; 

        }
    }
    private void PlayIfNotPlaying(AudioClip clip)
    {
        source.Stop();
        source.clip = clip;
        source.loop = true;
        source.Play();
    }
}
