const el = selector => document.querySelector(selector);
const canvas = el('#world'), cover = el('#cover'), start = el('#start'), msg = el('#msg');
const nav = el('nav'), help = el('dialog'), full = el('#full');
let ready = false;
document.querySelectorAll('.help').forEach(button => button.onclick = () => help.showModal());
full.hidden = !document.fullscreenEnabled;
full.onclick = async () => {
  if (document.fullscreenElement) await document.exitFullscreen();
  else await document.documentElement.requestFullscreen();
  canvas.focus();
};
document.onfullscreenchange = () => full.textContent = document.fullscreenElement ? '창 모드' : '전체 화면';
document.onpointerlockchange = () => nav.hidden = !ready || !!document.pointerLockElement;
function fail(message) {
  msg.textContent = message;
  start.textContent = '다시 시도';
  start.disabled = false;
  start.onclick = () => location.reload();
}
start.onclick = () => {
  if (!document.createElement('canvas').getContext('webgl2')) {
    fail('WebGL 2를 지원하는 PC 브라우저에서 그래픽 가속을 켜 주세요.');
    return;
  }
  start.disabled = true;
  start.textContent = '정원 준비 중';
  msg.textContent = '0%';
  const prefix = 'Build/Starlight.';
  const loader = document.createElement('script');
  loader.src = prefix + 'loader.js';
  loader.onerror = () => fail('로더를 내려받지 못했습니다. 인터넷 연결을 확인해 주세요.');
  loader.onload = async () => {
    try {
      await createUnityInstance(canvas,{
        dataUrl:prefix+'data.unityweb',frameworkUrl:prefix+'framework.js.unityweb',
        codeUrl:prefix+'wasm.unityweb',streamingAssetsUrl:'StreamingAssets',
        companyName:'solus9403',productName:'Prism Starlight',productVersion:'1.0',
        devicePixelRatio:Math.min(1,1800/Math.max(innerWidth,1))
      }, ratio => msg.textContent = ratio >= .99 ? '정원을 여는 중…' : Math.round(ratio*100)+'%');
      ready = true;
      cover.hidden = true;
      nav.hidden = false;
      canvas.focus();
    } catch(error) {
      console.error(error);
      fail('정원을 열지 못했습니다. 데스크톱 브라우저에서 새로고침해 주세요.');
    }
  };
  document.head.appendChild(loader);
};
