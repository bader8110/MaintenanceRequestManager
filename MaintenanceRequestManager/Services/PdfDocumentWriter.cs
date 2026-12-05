using System.Globalization;
using System.Text;
namespace MaintenanceRequestManager.Services;
// Small PDF 1.4 container. Pages are high-resolution rendered JPEGs so Arabic
// shaping, branding and fonts remain identical on machines without those fonts.
public static class PdfDocumentWriter {
 public static void Write(Stream output,IReadOnlyList<byte[]> pages,string author,string title){
  if(!output.CanSeek||!output.CanWrite)throw new ArgumentException("A seekable writable stream is required.");
  if(pages.Count==0)throw new ArgumentException("At least one page is required.");
  var offsets=new List<long>{0};
  void Raw(string text){output.Write(Encoding.ASCII.GetBytes(text));}
  void Obj(int id,string text){if(id!=offsets.Count)throw new InvalidOperationException("Invalid PDF object order.");offsets.Add(output.Position);Raw($"{id} 0 obj\n{text}\nendobj\n");}
  string Hex(string value)=>"<FEFF"+Convert.ToHexString(Encoding.BigEndianUnicode.GetBytes(value))+">";
  Raw("%PDF-1.4\n%TAMAM\n");
  Obj(1,"<< /Type /Catalog /Pages 2 0 R >>");
  Obj(2,$"<< /Type /Pages /Count {pages.Count} /Kids ["+string.Join(" ",Enumerable.Range(0,pages.Count).Select(i=>$"{4+i*3} 0 R"))+"] >>");
  Obj(3,$"<< /Title {Hex(title)} /Author {Hex(author)} /Creator (TAMAM 4.3) /CreationDate (D:{DateTime.UtcNow.ToString("yyyyMMddHHmmss",CultureInfo.InvariantCulture)}Z) >>");
  for(int i=0;i<pages.Count;i++){
   int page=4+i*3,image=page+1,content=page+2;
   Obj(page,$"<< /Type /Page /Parent 2 0 R /MediaBox [0 0 841.89 595.28] /Resources << /XObject << /Im0 {image} 0 R >> >> /Contents {content} 0 R >>");
   offsets.Add(output.Position);Raw($"{image} 0 obj\n<< /Type /XObject /Subtype /Image /Width 1754 /Height 1240 /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {pages[i].Length} >>\nstream\n");output.Write(pages[i]);Raw("\nendstream\nendobj\n");
   const string commands="q\n841.89 0 0 595.28 0 0 cm\n/Im0 Do\nQ\n";
   Obj(content,$"<< /Length {Encoding.ASCII.GetByteCount(commands)} >>\nstream\n{commands}endstream");
  }
  long xref=output.Position;Raw($"xref\n0 {offsets.Count}\n0000000000 65535 f \n");foreach(long offset in offsets.Skip(1))Raw(offset.ToString("D10",CultureInfo.InvariantCulture)+" 00000 n \n");
  Raw($"trailer\n<< /Size {offsets.Count} /Root 1 0 R /Info 3 0 R >>\nstartxref\n{xref}\n%%EOF\n");
 }
}
