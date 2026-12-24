uniform vec4 uTon, uUv; uniform sampler2D tArka; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){ vec2 u=vec2(vM.x*uUv.x+0.5+uUv.z,1.0-(1.0-vM.y)*uUv.y-uUv.w); cikti=vec4(kareT(texture(tArka,u).rgb)*uTon.rgb*1.15,1.0); }
