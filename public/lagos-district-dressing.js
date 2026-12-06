/* Lagos district dressing: lightweight, original street props for the live Three.js city.
 * Runs after the core city scene exists. All repeated props use InstancedMesh to limit draw calls.
 */
(function(){
  'use strict';
  const MAX_WAIT=40, RETRY_MS=500;
  let attempts=0;
  function start(){
    const scene=window.scene, THREE=window.THREE;
    if(!scene||!THREE||scene.children.length<40){
      if(++attempts<MAX_WAIT)setTimeout(start,RETRY_MS);
      else console.warn('[LagosDressing] scene was not ready; skipped decoration pass');
      return;
    }
    if(scene.userData&&scene.userData.lagosDressingApplied)return;
    scene.userData=scene.userData||{};
    scene.userData.lagosDressingApplied=true;

    const districts=[
      {name:'VI / EKO',x:0,z:0,accent:0xd7a94c,palm:true,market:false},
      {name:'LEKKI',x:192,z:160,accent:0x168b83,palm:true,market:false},
      {name:'IKEJA',x:-192,z:-96,accent:0xe56b3f,palm:false,market:false},
      {name:'SURULERE',x:-192,z:96,accent:0xd69b45,palm:true,market:false},
      {name:'MAINLAND MARKET',x:32,z:192,accent:0xc65a32,palm:true,market:true}
    ];
    const placements=[];
    districts.forEach((d,di)=>{
      // Keep props on the edge of the existing 64m street blocks, not in building footprints.
      const offsets=[[-27,-24],[-27,24],[27,-24],[27,24]];
      offsets.forEach((o,i)=>placements.push({d,x:d.x+o[0],z:d.z+o[1],i,di}));
    });
    const dummy=new THREE.Object3D();
    function instanced(geo,mat,items){
      if(!items.length)return;
      const mesh=new THREE.InstancedMesh(geo,mat,items.length);
      items.forEach((p,i)=>{
        dummy.position.set(p.x,p.y||0,p.z);
        dummy.rotation.set(p.rx||0,p.ry||0,p.rz||0);
        dummy.scale.set(p.sx||1,p.sy||1,p.sz||1);
        dummy.updateMatrix();mesh.setMatrixAt(i,dummy.matrix);
        if(p.color&&mesh.setColorAt)mesh.setColorAt(i,new THREE.Color(p.color));
      });
      mesh.instanceMatrix.needsUpdate=true;
      if(mesh.instanceColor)mesh.instanceColor.needsUpdate=true;
      mesh.castShadow=false;mesh.receiveShadow=true;scene.add(mesh);
      return mesh;
    }
    const palmTrunks=[],palmLeaves=[],lampPoles=[],lampHeads=[],benchSeats=[],benchLegs=[],planterBases=[],planterPlants=[],stallCounters=[],stallCanopies=[],bollards=[];
    placements.forEach(p=>{
      const {d,x,z,i}=p;
      if(d.palm&&(i===0||i===3)){
        palmTrunks.push({x,y:3.1,z,sx:.38,sy:3.1,sz:.38});
        for(let k=0;k<6;k++)palmLeaves.push({x:x+Math.cos(k*Math.PI/3)*1.35,y:5.65-Math.abs(Math.sin(k*Math.PI/3))*.18,z:z+Math.sin(k*Math.PI/3)*1.35,rx:Math.sin(k*Math.PI/3)*-.38,rz:Math.cos(k*Math.PI/3)*.38,sx:.22,sy:1.65,sz:.48,color:k%2?0x277d46:0x3c9b54});
      }
      lampPoles.push({x:x+(i%2?2:-2),y:3.1,z:z+(i<2?2:-2),sx:.12,sy:3.1,sz:.12});
      lampHeads.push({x:x+(i%2?2:-2),y:6.15,z:z+(i<2?2:-2),sx:.48,sy:.18,sz:.38});
      if(i===1||i===2){
        benchSeats.push({x:x+(i===1?2:-2),y:.65,z:z,sx:2.1,sy:.16,sz:.65});
        for(const side of [-.8,.8])benchLegs.push({x:x+(i===1?2:-2)+side,y:.32,z,sx:.14,sy:.62,sz:.48});
      }
      planterBases.push({x:x+(i%2? -4:4),y:.32,z:z+(i<2?-4:4),sx:1.7,sy:.64,sz:1.7,color:d.market?0x8b5b38:0x9a9c91});
      planterPlants.push({x:x+(i%2?-4:4),y:1.25,z:z+(i<2?-4:4),sx:.62,sy:1.25,sz:.62,color:d.market?0x4f8b43:0x39804b});
      if(d.market){
        stallCounters.push({x:x+(i%2?3:-3),y:.65,z:z+(i<2?3:-3),sx:2.4,sy:1.3,sz:1.25});
        stallCanopies.push({x:x+(i%2?3:-3),y:2.0,z:z+(i<2?3:-3),sx:2.8,sy:.18,sz:1.65,color:[0xd85b3f,0xe7b94e,0x2f8c78,0xf0e4c8][i]});
      }else{
        for(let b=0;b<2;b++)bollards.push({x:x+(b?1.2:-1.2),y:.55,z:z+(i<2?5:-5),sx:.16,sy:.55,sz:.16});
      }
    });
    const mat=(color,roughness)=>new THREE.MeshLambertMaterial({color,roughness:roughness===undefined?1:roughness});
    instanced(new THREE.CylinderGeometry(.24,.42,1,7),mat(0x765036),palmTrunks);
    instanced(new THREE.ConeGeometry(.28,1,5),mat(0x2e8c4d),palmLeaves);
    instanced(new THREE.CylinderGeometry(.09,.13,1,6),mat(0x3f4548),lampPoles);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0xf4d88b),lampHeads);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0x765b3d),benchSeats);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0x454545),benchLegs);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0xaaa99a),planterBases);
    instanced(new THREE.SphereGeometry(1,7,5),mat(0x43864a),planterPlants);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0x805536),stallCounters);
    instanced(new THREE.BoxGeometry(1,1,1),mat(0xffffff),stallCanopies);
    instanced(new THREE.CylinderGeometry(.14,.2,1,6),mat(0xe3b64d),bollards);

    // District identity signs: small readable landmarks, not giant UI billboards.
    districts.forEach((d,i)=>{
      const group=new THREE.Group();group.position.set(d.x+30,.1,d.z-30);
      const post=new THREE.Mesh(new THREE.BoxGeometry(.22,3.4,.22),mat(0x39444a));post.position.y=1.7;group.add(post);
      const panel=new THREE.Mesh(new THREE.BoxGeometry(7.8,1.65,.24),new THREE.MeshLambertMaterial({color:d.accent}));panel.position.set(0,3.05,0);group.add(panel);
      const canvas=document.createElement('canvas');canvas.width=512;canvas.height=128;
      const ctx=canvas.getContext('2d');ctx.fillStyle='#ffffff';ctx.font='bold 46px Arial';ctx.textAlign='center';ctx.textBaseline='middle';ctx.fillText(d.name,256,64);
      const tex=new THREE.CanvasTexture(canvas);tex.needsUpdate=true;
      const label=new THREE.Mesh(new THREE.PlaneGeometry(7.4,1.35),new THREE.MeshBasicMaterial({map:tex,transparent:true,side:THREE.DoubleSide}));
      label.position.set(0,3.05,.14);group.add(label);scene.add(group);
    });
    console.info('[LagosDressing] Added district street props:',placements.length,'street locations across',districts.length,'districts');
  }
  if(document.readyState==='complete')setTimeout(start,900);
  else window.addEventListener('load',()=>setTimeout(start,900),{once:true});
})();
