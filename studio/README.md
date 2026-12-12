[← Barış](https://github.com/barismsi) &nbsp; / &nbsp; [Color Reveal](https://github.com/barismsi/barismsi-color-reveal)

# One knot, one moving volume

<img src="../assets/kinetic.svg" width="100%" alt="A color volume sweeps through a steel trefoil knot."/>

The camera is still. The knot is still. Only a box moves.

## Scrub the shot

Open any frame to compare the effect. The numbers refer to the 41 positions of the controller, starting at zero.

<details>
<summary><strong>00 / 40</strong> &nbsp; Outside the sculpture</summary>

<img src="frame-0.webp" width="520" alt="Color Reveal pass at position 0 of 40"/>

</details>

<details>
<summary><strong>14 / 40</strong> &nbsp; The left bend</summary>

<img src="frame-14.webp" width="520" alt="Color Reveal pass at position 14 of 40"/>

</details>

<details open>
<summary><strong>22 / 40</strong> &nbsp; The crossover</summary>

<img src="frame-22.webp" width="520" alt="Color Reveal pass at position 22 of 40"/>

</details>

<details>
<summary><strong>30 / 40</strong> &nbsp; The far side</summary>

<img src="frame-30.webp" width="520" alt="Color Reveal pass at position 30 of 40"/>

</details>

<details>
<summary><strong>40 / 40</strong> &nbsp; Full color</summary>

<img src="frame-40.webp" width="520" alt="Color Reveal pass at position 40 of 40"/>

</details>

## Building the shot

1. **Form.** I spaced 196 metal fins around a trefoil knot and threaded an emissive tube through the middle.
2. **Light.** Long, narrow area lights trace the edges. The orange bands catch a warmer reflection from the core.
3. **Mask.** I used one [Color Reveal](https://github.com/barismsi/barismsi-color-reveal) controller in Blender 5.2.2. Its center moves from −9.05 to −0.65 on X. The camera, lights and sculpture stay fixed.
4. **Playback.** I rendered 41 positions with Cycles. A grayscale map records when each pixel gains color. The SVG uses that map to approximate the transition in an eight-second loop. Reduced motion shows the full-color composition.

[Color Reveal source](https://github.com/barismsi/barismsi-color-reveal/tree/main/src/barismsi_color_reveal) &nbsp; / &nbsp; [Installation](https://github.com/barismsi/barismsi-color-reveal#installation)
