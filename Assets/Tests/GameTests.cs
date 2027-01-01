using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using static UnityEngine.Object;

public class GameTests
{
    GameManager game;
    LivesManager lives;
    ScoreManager score;
    PlayerRespawn player;

    [UnitySetUp]
    public IEnumerator StartNewGame()
    {
        yield return SceneManager.LoadSceneAsync("GameScene");
        yield return null;
        game = FindFirstObjectByType<GameManager>();
        lives = FindFirstObjectByType<LivesManager>();
        score = FindFirstObjectByType<ScoreManager>();
        player = FindFirstObjectByType<PlayerRespawn>();
        game.Play();
    }

    [Test]
    public void PlayerStartsWithThreeLives()
    {
        Assert.AreEqual(3, lives.Remaining);
    }

    [Test]
    public void OneDeathCostsOneLife()
    {
        player.Die();
        Assert.AreEqual(2, lives.Remaining);
        Assert.AreEqual(1, lives.Deaths);
    }

    [UnityTest]
    public IEnumerator CollectingOneCoinAddsTenPoints()
    {
        Coin coin = FindFirstObjectByType<Coin>();
        Assert.IsNotNull(coin);
        Assert.AreEqual(0, score.Score);
        player.GetComponent<Rigidbody2D>().position = coin.transform.position;
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.AreEqual(10, score.Score);
        Assert.IsTrue(coin == null, "The coin should disappear.");
    }

    [Test]
    public void RestartingResetsTheScore()
    {
        score.AddPoints(20);
        Assert.AreEqual(20, score.Score);
        game.Play();
        Assert.AreEqual(0, score.Score);
    }

    [Test]
    public void EnemyPoolReusesReturnedEnemy()
    {
        var pool = FindFirstObjectByType<EnemyPool>();
        var points = GameObject.Find("EnemySpawnPoints").transform;
        var settings = ScriptableObject.CreateInstance<EnemySettings>();
        try
        {
            // Fill the pool so only the returned enemy can be reused.
            for (int i = 0; i < 5; i++)
                pool.Spawn(points.GetChild(i), settings);
            Assert.AreEqual(5, pool.ActiveCount);

            Transform first = points.GetChild(0);
            Hazard enemy = first.GetComponentInChildren<Hazard>();
            Assert.IsNotNull(enemy);
            pool.ReturnEnemy(enemy);
            Assert.IsFalse(enemy.gameObject.activeSelf);
            Assert.AreEqual(4, pool.ActiveCount);

            pool.Spawn(first, settings);
            Assert.AreSame(enemy, first.GetComponentInChildren<Hazard>());
            Assert.AreEqual(5, pool.ActiveCount);
        }
        finally
        {
            pool.ReturnAll();
            Destroy(settings);
        }
    }
}
