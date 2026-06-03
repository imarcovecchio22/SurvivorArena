using UnityEngine;

/// <summary>
/// Configura un ParticleSystem en código para diferenciar visualmente cada tipo de enemigo.
/// Se añade dinámicamente desde EnemyController.ApplyData() según el EnemyDataSO.
/// </summary>
public class EnemyParticleEffect : MonoBehaviour
{
    private ParticleSystem _ps;

    public void Init(EnemyParticleType type)
    {
        if (type == EnemyParticleType.None) return;

        _ps = gameObject.AddComponent<ParticleSystem>();
        _ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        // Renderer 2D compatible
        var rend = _ps.GetComponent<ParticleSystemRenderer>();
        rend.material     = new Material(Shader.Find("Sprites/Default"));
        rend.sortingOrder = 4;

        switch (type)
        {
            case EnemyParticleType.SpeedTrail: ConfigureSpeedTrail(); break;
            case EnemyParticleType.Smoke:      ConfigureSmoke();      break;
            case EnemyParticleType.Fire:        ConfigureFire();       break;
        }

        _ps.Play();
    }

    // ---------------------------------------------------------------
    // Veloz — chispas amarillas pequeñas
    // ---------------------------------------------------------------

    private void ConfigureSpeedTrail()
    {
        var main     = _ps.main;
        var emission = _ps.emission;
        var shape    = _ps.shape;
        var col      = _ps.colorOverLifetime;

        main.startLifetime  = new ParticleSystem.MinMaxCurve(0.2f, 0.35f);
        main.startSpeed     = new ParticleSystem.MinMaxCurve(0.8f, 2f);
        main.startSize      = new ParticleSystem.MinMaxCurve(0.04f, 0.1f);
        main.startColor     = new ParticleSystem.MinMaxGradient(
                                  new Color(1f, 1f, 0.4f, 0.9f),
                                  new Color(1f, 0.85f, 0.1f, 0.7f));
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles    = 40;

        emission.rateOverTime = 25f;

        shape.enabled   = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius    = 0.28f;

        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 1f, 0.5f), 0f),
                    new GradientColorKey(new Color(1f, 0.8f, 0f),  1f) },
            new[] { new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f) });
        col.color = new ParticleSystem.MinMaxGradient(grad);
    }

    // ---------------------------------------------------------------
    // Tanque — humo gris que sube
    // ---------------------------------------------------------------

    private void ConfigureSmoke()
    {
        var main     = _ps.main;
        var emission = _ps.emission;
        var shape    = _ps.shape;
        var col      = _ps.colorOverLifetime;
        var size     = _ps.sizeOverLifetime;

        main.startLifetime   = new ParticleSystem.MinMaxCurve(0.9f, 1.4f);
        main.startSpeed      = new ParticleSystem.MinMaxCurve(0.3f, 0.7f);
        main.startSize       = new ParticleSystem.MinMaxCurve(0.15f, 0.3f);
        main.startColor      = new ParticleSystem.MinMaxGradient(
                                   new Color(0.4f, 0.4f, 0.45f, 0.55f),
                                   new Color(0.6f, 0.6f, 0.65f, 0.35f));
        main.gravityModifier  = -0.15f;   // sube lentamente
        main.simulationSpace  = ParticleSystemSimulationSpace.World;
        main.maxParticles     = 25;

        emission.rateOverTime = 7f;

        shape.enabled   = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius    = 0.55f;

        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(0.5f, 0.5f, 0.55f), 0f),
                    new GradientColorKey(new Color(0.7f, 0.7f, 0.75f), 1f) },
            new[] { new GradientAlphaKey(0.55f, 0f),
                    new GradientAlphaKey(0f,    1f) });
        col.color = new ParticleSystem.MinMaxGradient(grad);

        // Se expande al subir
        size.enabled = true;
        var curve = new AnimationCurve();
        curve.AddKey(0f, 0.5f);
        curve.AddKey(1f, 1.5f);
        size.size = new ParticleSystem.MinMaxCurve(1f, curve);
    }

    // ---------------------------------------------------------------
    // Explosivo — fuego naranja/rojo que parpadea
    // ---------------------------------------------------------------

    private void ConfigureFire()
    {
        var main     = _ps.main;
        var emission = _ps.emission;
        var shape    = _ps.shape;
        var col      = _ps.colorOverLifetime;

        main.startLifetime   = new ParticleSystem.MinMaxCurve(0.25f, 0.5f);
        main.startSpeed      = new ParticleSystem.MinMaxCurve(0.8f, 2.5f);
        main.startSize       = new ParticleSystem.MinMaxCurve(0.07f, 0.18f);
        main.startColor      = new ParticleSystem.MinMaxGradient(
                                   new Color(1f, 0.55f, 0.1f, 1f),
                                   new Color(1f, 0.2f,  0.0f, 1f));
        main.gravityModifier  = -0.4f;   // las chispas suben
        main.simulationSpace  = ParticleSystemSimulationSpace.World;
        main.maxParticles     = 50;

        emission.rateOverTime = 30f;

        shape.enabled   = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius    = 0.32f;

        col.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new[] { new GradientColorKey(new Color(1f, 0.6f, 0.1f), 0f),
                    new GradientColorKey(new Color(1f, 0.1f, 0.0f), 0.6f),
                    new GradientColorKey(new Color(0.3f, 0.1f, 0f),  1f) },
            new[] { new GradientAlphaKey(1f,  0f),
                    new GradientAlphaKey(0.7f, 0.5f),
                    new GradientAlphaKey(0f,   1f) });
        col.color = new ParticleSystem.MinMaxGradient(grad);
    }
}
