using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jhon : MonoBehaviour
{
    public GameObject BulletPrefab;
    private float LastShoot;
    public int Health = 3;

    // Update is called once per frame
    void Update()
    {
        RobotMove objetivo = RobotMove.MasCercano(transform.position);
        if (objetivo == null) return;

        Vector3 direction = objetivo.transform.position - transform.position;
        if (direction.x >= 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
        else transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);

        float distance = Mathf.Abs(objetivo.transform.position.x - transform.position.x);

        if(distance < 1.0f && Time.time > LastShoot + 0.25f)
        {
            Shoot();
            LastShoot = Time.time;
        }
    }
    private void Shoot()
    {
        Vector3 direction;
        if (transform.localScale.x == 1.0f) direction = Vector3.right;
        else direction = Vector3.left;

        GameObject bullet = Instantiate(BulletPrefab, transform.position + direction * 0.1f, Quaternion.identity);
        bullet.GetComponent<Bullet>().SetDirection(direction);
        SonidoNivel.SonarSiSeVe(Efecto.DisparoEnemigo, transform.position);
    }
    public void Hit()
    {
        Health = Health - 1;
        SonidoNivel.SonarSiSeVe(Health == 0 ? Efecto.MuerteEnemigo : Efecto.GolpeEnemigo, transform.position);
        if (Health == 0) Destroy(gameObject);
    }
}

