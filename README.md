# Práctica Casa VR — Entorno Interactivo en Unity

Proyecto de entorno virtual interactivo desarrollado en **Unity 6 (`6000.6.5f1`, URP)** para la materia de Realidad Virtual (**ESCOM – IPN**).

- **Alumno:** Acevedo Cárdenas Anthony Gael
- **Escena principal:** `Assets/Scenes/CasaModerna_14x12.unity`

## Características principales
- **Casa moderna 14 × 12 m** con distribución independiente desde pasillo central: Sala, Comedor, Cocina equipada (isla, bancos, campana, cafetera), Baño completo, 2 Recámaras independientes, Cuarto de Lavado (lavadora, lavadero, boiler, cesto de ropa, estante de detergentes, burro de planchar, tendedero y cubeta/trapeador modelados en SolidCraft y Blender 5.3) y Garaje con Vocho.
- **9 apagadores funcionales (`LightSwitch.cs` + `SwitchInteractor.cs`):** encienden/apagan la lámpara y luz de cada cuarto con tecla basculante, LED indicador y clic de audio procedural.
- **Espejo funcional en tiempo real (`BathroomMirror.cs`):** reflejo planar en vivo mediante `RenderTexture` en el baño.
- **Ventanas transparentes URP** en fachadas exteriores y **puertas interiores atravesables**.
- **TV en la sala** con pantalla iluminada y luz ambiental suave.
- **Física en vajilla de comedor:** platos, tazones, vasos, copas transparentes y botella con `Rigidbody` (gravedad) y `MeshCollider` convexo.
- **Sonido ambiental tranquilo (`AmbientSound.cs`):** audio procedural en loop continuo.

## Controles
- **`W A S D` / Flechas:** caminar (`Speed = 1`)
- **`Shift` (mantener):** correr (`Sprint Speed = 2.2`)
- **Mouse:** rotar cámara en primera persona (`ESC` para liberar cursor)
- **`E` o `Clic izquierdo`:** encender / apagar el interruptor al que apuntas
