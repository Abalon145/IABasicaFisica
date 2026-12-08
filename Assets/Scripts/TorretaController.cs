using UnityEngine;

public class TorretaController : MonoBehaviour
{
    //Tipo de bala que utiliza el bojeto
    public GameObject balaTorreta;

    //Punto de origen de las balas
    public GameObject torreta;

    //Objetivo de la torreta
    public GameObject enemy;

    //Base del cañon desde la que se disparan las balas
    public Transform baseTorreta;

    private float speed = 15.0f;

    private float rotSpeed = 5.0f;

    static float delayReset = 0.2f;

    float delay = delayReset; 
    
    void CreateBullet() 
    {
        GameObject shell = Instantiate(balaTorreta, torreta.transform.position, torreta.transform.rotation);
        shell.GetComponent<Rigidbody>().linearVelocity = speed * baseTorreta.forward;
    }

    float? RotateTurret() {
        float? angle = CalculateAngle(true); // usamos a solución de menor ángulo

        if (angle != null) {
            // Asignamos a rotación local en X para que o canón apunte cara arriba/abaixo
            baseTorreta.localEulerAngles = new Vector3(360.0f - (float)angle, 0.0f, 0.0f);
        }
        return angle;
    }

    float? CalculateAngle(bool low) {
        Vector3 targetDir = enemy.transform.position - this.transform.position;
        float y = targetDir.y; // altura relativa
        targetDir.y = 0.0f;
        //float x = targetDir.magnitude - 1.0f; // distancia horizontal (axustada substraendo 1)
        float x = targetDir.magnitude - 2.0f;
        float gravity = 9.8f;
        float sSqr = speed * speed;
        float underTheSqrRoot = (sSqr * sSqr) - gravity * (gravity * x * x + 2 * y * sSqr);

        if (underTheSqrRoot >= 0.0f) {
            // Hai solucións reais; calculamos as dúas posibles (alta e baixa)
            float root = Mathf.Sqrt(underTheSqrRoot);
            float highAngle = sSqr + root;
            float lowAngle = sSqr - root;

            if (low) return (Mathf.Atan2(lowAngle, gravity * x) * Mathf.Rad2Deg);
            else return (Mathf.Atan2(highAngle, gravity * x) * Mathf.Rad2Deg);
        } else
            // Non hai solución física para os parámetros dados
            return null;
    }

    // Update is called once per frame
    void Update()
    {
        // Actualizamos o temporizador de disparo
        delay -= Time.deltaTime;

        // Rota a unidade (só no eixe Y) cara ao obxectivo para seguir o movemento horizontal
        Vector3 direction = (enemy.transform.position - this.transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0.0f, direction.z));
        this.transform.rotation = Quaternion.Slerp(this.transform.rotation, lookRotation, Time.deltaTime * rotSpeed);

        // Intentamos obter un ángulo balístico para o canón
        float? angle = RotateTurret();

        // Se temos un ángulo válido e o temporizador permite disparar, creamos a bala
        if (angle != null && delay <= 0.0f) {
            CreateBullet();
            delay = delayReset;
        } 
    }
}
