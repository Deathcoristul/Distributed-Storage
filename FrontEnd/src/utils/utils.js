import byteSize from 'byte-size';

export function formatDate(isoString) {
  const date = new Date(isoString);

  const day = ("0" + date.getDate()).slice(-2);
  const month = ("0" + (date.getMonth() + 1)).slice(-2);
  const year = date.getFullYear();

  const hours = ("0" + date.getHours()).slice(-2);
  const minutes = ("0" + date.getMinutes()).slice(-2);
  const seconds = ("0" + date.getSeconds()).slice(-2);

  return `${day}/${month}/${year} ${hours}:${minutes}:${seconds}`;
}

export function validateEmail(email) {
  return String(email)
    .toLowerCase()
    .match(
      /^(([^<>()[\]\\.,;:\s@"]+(\.[^<>()[\]\\.,;:\s@"]+)*)|.(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/
    );
};

export function convertBytes(bytes) {
  let object = byteSize(bytes);
  return object.value + ' ' + object.unit.toUpperCase();
}

export function GetIcon(file) {
  if (file.isFolder) {
    return `${process.env.PUBLIC_URL}/icons/folder.svg`
  }

  let fileName = file.fileName.toLowerCase();

  if(fileName.endsWith('.pdf')){
    return `${process.env.PUBLIC_URL}/icons/pdf.svg`
  }

  if(fileName.endsWith('.doc') || fileName.endsWith('.docx') || fileName.endsWith('.odt') || fileName.endsWith('.rtf')){
    return `${process.env.PUBLIC_URL}/icons/docx.svg`
  }

  if(fileName.endsWith('.xls') || fileName.endsWith('.xlsx')){
    return `${process.env.PUBLIC_URL}/icons/spreadsheet.svg`
  }

  if(fileName.endsWith('.ppt') || fileName.endsWith('.pptx')){
    return `${process.env.PUBLIC_URL}/icons/presentation.svg`
  }

  if(fileName.endsWith('.zip') || fileName.endsWith('.rar') || fileName.endsWith('.tar.gz')){
    return `${process.env.PUBLIC_URL}/icons/archive.svg`
  }

  if(fileName.endsWith('.jpg') || fileName.endsWith('.jpeg') || fileName.endsWith('.png')){
    return `${process.env.PUBLIC_URL}/icons/photo.svg`
  }

  if(fileName.endsWith('.mp4') || fileName.endsWith('.avi') || fileName.endsWith('.mov') || fileName.endsWith('.flv')|| fileName.endsWith('.mkv') || fileName.endsWith('.webm')){
    return `${process.env.PUBLIC_URL}/icons/slideshow.svg`
  }

  if(fileName.endsWith('.txt') || fileName.endsWith('.sql')){
    return `${process.env.PUBLIC_URL}/icons/text.svg`
  }
  return `${process.env.PUBLIC_URL}/icons/document.svg`
}