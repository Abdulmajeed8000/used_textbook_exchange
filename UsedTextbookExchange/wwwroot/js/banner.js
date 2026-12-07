function highlightBanner() {
    var bannerImg = document.getElementById("bannerImg");
    var bannerText = document.getElementById("bannerText");
    bannerImg.style.border = "3px solid #16a085";
    bannerText.innerHTML = "أهلاً بك في بوابة طلاب جامعة الملك عبدالعزيز لتبادل الكتب";
    bannerText.style.color = "#16a085";
}

function resetBanner() {
    var bannerImg = document.getElementById("bannerImg");
    var bannerText = document.getElementById("bannerText");
    bannerImg.style.border = "none";
    bannerText.innerHTML = "منصة تبادل الكتب الجامعية المستعملة";
    bannerText.style.color = "#2c3e50";
}