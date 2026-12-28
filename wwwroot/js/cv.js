(() => {
 const fields = ['FullName','Email','Phone','City','About','Education','Skills','Projects','Experience','Certificates'];
 const defaults = {FullName:'Ad Soyad', Email:'E-posta', Phone:'Telefon', City:'Şehir', About:'Kendinizi kısaca tanıtın.', Education:'Eğitim bilgilerinizi ekleyin.', Skills:'Becerilerinizi ekleyin.', Projects:'Projelerinizi ekleyin.', Experience:'Deneyimlerinizi ekleyin.', Certificates:'Sertifikalarınızı ekleyin.'};
 function update() {
   fields.forEach(key => { const input = document.getElementById(key), output = document.getElementById('p'+key); if (input && output) output.textContent = input.value.trim() || defaults[key]; });
   const contact = ['Email','Phone','City'].map(k => document.getElementById(k)?.value.trim()).filter(Boolean);
   document.getElementById('pContact').textContent = contact.join(' · ') || 'E-posta · Telefon · Şehir';
   const template = document.getElementById('Template')?.value;
   document.getElementById('cvLive')?.classList.toggle('classic', template === 'classic');
 }
 fields.concat(['Template']).forEach(key => document.getElementById(key)?.addEventListener('input', update));
 update();
})();