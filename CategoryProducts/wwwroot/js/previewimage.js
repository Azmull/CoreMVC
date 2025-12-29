function previewImage(inputFile, btn, noImageUrl) {
  var file = inputFile.files[0];
  var allowTypes = "image.*";
  if (file.type.match(allowTypes)) {
    btn.prop("disabled", false);
    var reader = new FileReader();
    reader.onload = function (e) {
      var imageUrl = e.target.result;
      inputFile.previousElementSibling.src = imageUrl;
      inputFile.previousElementSibling.title = file.name;
    };
    reader.readAsDataURL(file);
  }
  else {
    alert("不合法的檔案上傳類型!");
    btn.prop("disabled", true);
    inputFile.value = "";
    inputFile.previousElementSibling.src = noImageUrl;
    inputFile.previousElementSibling.title = "尚無圖案";
  }
}
