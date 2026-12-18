import json
from pathlib import Path
import xlsxwriter
root=Path(r'D:\codex\newfresh')
out=root/'reference/analysis/mov-output'
run=out/'01_\u963f\u5c14\u6cd5vs\u4f1e_BV1JZ4y1G742'
meta=json.loads((run/'metadata.json').read_text(encoding='utf-8'))
video=next(s for s in meta['probe']['streams'] if s['codec_type']=='video')
audio=next((s for s in meta['probe']['streams'] if s['codec_type']=='audio'),None)
fmt=meta['probe']['format']
path=out/'\u89c6\u9891\u5206\u6790\u7d22\u5f15.xlsx'
wb=xlsxwriter.Workbook(str(path)); wb.set_properties({'title':'FlashManFight \u89c6\u9891\u5206\u6790\u7d22\u5f15 1.0'})
blue='#1F4E78'; green='#548235'; gray='#7F7F7F'
title=wb.add_format({'bold':True,'font_color':'white','bg_color':blue,'font_size':14,'align':'left','valign':'vcenter'})
subtitle=wb.add_format({'italic':True,'font_color':'#666666','valign':'vcenter'})
header=wb.add_format({'bold':True,'font_color':'white','bg_color':'#5B9BD5','align':'center','valign':'vcenter','text_wrap':True,'border':1})
body=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#D9E2F3'})
number=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#D9E2F3','num_format':'0.00'})
rec_header=wb.add_format({'bold':True,'font_color':'white','bg_color':'#70AD47','align':'center','valign':'vcenter','text_wrap':True,'border':1})
rec_body=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#E2F0D9'})
guide_header=wb.add_format({'bold':True,'font_color':'white','bg_color':gray,'align':'center','valign':'vcenter','text_wrap':True,'border':1})
ws=wb.add_worksheet('\u89c6\u9891\u7d22\u5f15'); ws.hide_gridlines(2); ws.set_tab_color(blue); ws.merge_range('A1:L1','FlashManFight \u89c6\u9891\u5206\u6790\u7d22\u5f15 1.0',title); ws.set_row(0,26); ws.merge_range('A2:L2','\u7ef4\u62a4\u76ee\u5f55\uff1areference/mov/B\u7ad9\u706b\u67f4\u4ebaHyunsDojo\u3002\u76f8\u5bf9\u5730\u5740\u4ee5\u4ed3\u5e93\u6839\u76ee\u5f55\u4e3a\u57fa\u51c6\u3002',subtitle); ws.set_row(1,22)
headers=['\u89c6\u9891ID','\u89c6\u9891\u540d\u79f0','\u76f8\u5bf9\u5730\u5740','\u5206\u6790\u72b6\u6001','\u5206\u6790\u8f93\u51fa\u76ee\u5f55','\u65f6\u957f\uff08\u79d2\uff09','\u5e27\u7387','\u5206\u8fa8\u7387','\u89c6\u9891\u7f16\u7801','\u97f3\u9891','\u5206\u6790\u65e5\u671f','\u5907\u6ce8']; ws.write_row('A4',headers,header); ws.set_row(3,34)
row=['VID-0001',meta['video_name'],meta['source_relative'],'\u5df2\u5206\u6790','reference/analysis/mov-output/01_\u963f\u5c14\u6cd5vs\u4f1e_BV1JZ4y1G742',float(fmt['duration']),video.get('avg_frame_rate') or video.get('r_frame_rate'),f"{video['width']}\u00d7{video['height']}",video['codec_name'],f"\u6709\u97f3\u9891 / {audio['codec_name']}" if audio else '\u65e0\u97f3\u9891','2026-12-17','\u9996\u4e2a\u89c6\u9891\uff0c\u5b8c\u6210\u5a92\u4f53\u4e8b\u5b9e\u3001\u5168\u5e27\u6307\u6807\u3001\u6982\u89c8\u56fe\u548c\u9010\u5e27\u5bfc\u51fa'];
for c,v in enumerate(row): ws.write(4,c,v,number if c==5 else body)
ws.set_row(4,44); ws.autofilter('A4:L5'); ws.freeze_panes(4,0)
for col,width in {'A':14,'B':42,'C':58,'D':12,'E':48,'F':12,'G':18,'H':18,'I':18,'J':18,'K':14,'L':42}.items(): ws.set_column(f'{col}:{col}',width)
rs=wb.add_worksheet('\u5206\u6790\u8bb0\u5f55'); rs.hide_gridlines(2); rs.set_tab_color(green); rs.merge_range('A1:I1','\u89c6\u9891\u5206\u6790\u8bb0\u5f55 1.0',title); rs.set_row(0,26); rs.merge_range('A2:I2','\u6bcf\u6761\u8bb0\u5f55\u5bf9\u5e94\u4e00\u4e2a\u53ef\u8ffd\u6eaf\u5206\u6790\u7ed3\u679c\u6216\u5f85\u590d\u6838\u4e8b\u9879\u3002',subtitle); rs.set_row(1,22)
rheaders=['\u5206\u6790ID','\u89c6\u9891ID','\u9636\u6bb5','\u7ed3\u679c\u6587\u4ef6','\u5206\u6790\u5185\u5bb9','\u72b6\u6001','\u8bc1\u636e\u7b49\u7ea7','\u6267\u884c\u8005','\u5907\u6ce8']; rs.write_row('A4',rheaders,rec_header); rs.set_row(3,34)
records=[['AN-0001','VID-0001','\u5a92\u4f53\u4e8b\u5b9e','metadata.json','ffprobe \u6d41\u3001\u7f16\u7801\u3001\u5206\u8fa8\u7387\u3001\u5e27\u7387\u3001\u65f6\u957f\u548c\u97f3\u9891\u4fe1\u606f','\u5df2\u5b8c\u6210','L0','\u81ea\u52a8','\u539f\u59cb\u89c6\u9891\u53ea\u8bfb'],['AN-0002','VID-0001','\u65f6\u95f4\u4e0e\u8fd0\u52a8','frame_metrics.csv','24 FPS \u5168\u5e27\u89e3\u7801\uff0c\u8bb0\u5f55\u4eae\u5ea6\u3001\u9ed1\u767d\u6bd4\u4f8b\u548c\u76f8\u90bb\u5e27\u5dee','\u5df2\u5b8c\u6210','L0/L1','\u81ea\u52a8','\u7528\u4e8e\u7b5b\u9009\u955c\u5934\u548c\u9ad8\u8fd0\u52a8\u533a\u95f4'],['AN-0003','VID-0001','\u65f6\u95f4\u6982\u89c8','overview.png','2 FPS \u516b\u683c\u6982\u89c8\u56fe\uff0c\u7528\u4e8e\u4eba\u5de5\u5b9a\u4f4d\u52a8\u4f5c\u6bb5','\u5df2\u5b8c\u6210','L1','\u4eba\u5de5\u590d\u6838','\u9700\u7ee7\u7eed\u6807\u6ce8\u955c\u5934\u548c\u89d2\u8272\u533a\u95f4'],['AN-0004','VID-0001','\u9010\u5e27\u590d\u6838','frames/','\u5168\u7247 252 \u5e27 JPEG\uff0c\u4f9b\u8eab\u4efd\u3001\u906e\u6321\u3001\u6b66\u5668\u548c\u63a5\u89e6\u6807\u6ce8','\u5df2\u5b8c\u6210','L1/L2','\u4eba\u5de5\u590d\u6838','\u4e0b\u4e00\u6b65\u5efa\u7acb\u5b9e\u4f53\u548c\u4e8b\u4ef6\u6807\u6ce8'],['AN-0005','VID-0001','\u52a8\u4f5c\u8bed\u4e49','analysis_summary.md','\u5b9a\u4e49\u9996\u8f6e\u590d\u6838\u91cd\u70b9\u548c\u81ea\u52a8\u6307\u6807\u9650\u5236','\u5f85\u4eba\u5de5','L3/L4','\u5f85\u6307\u5b9a','\u9700\u8981\u7ee7\u7eed\u8bb0\u5f55\u52a8\u4f5c\u5355\u5143\u548c\u7ed3\u679c\u4e8b\u4ef6']]
for r,vals in enumerate(records,4): rs.write_row(r,0,vals,rec_body); rs.set_row(r,34)
rs.autofilter('A4:I9'); rs.freeze_panes(4,0)
for col,width in {'A':14,'B':12,'C':18,'D':34,'E':58,'F':14,'G':14,'H':14,'I':38}.items(): rs.set_column(f'{col}:{col}',width)
g=wb.add_worksheet('\u5b57\u6bb5\u8bf4\u660e'); g.hide_gridlines(2); g.set_tab_color(gray); g.merge_range('A1:D1','\u5b57\u6bb5\u8bf4\u660e',title); g.set_row(0,26); g.write_row('A3',['\u5b57\u6bb5','\u542b\u4e49','\u586b\u5199\u89c4\u5219','\u793a\u4f8b'],guide_header); g.set_row(2,30)
fields=[['\u89c6\u9891ID','\u89c6\u9891\u7684\u7a33\u5b9a\u7d22\u5f15','\u65b0\u589e\u89c6\u9891\u9012\u589e\u7f16\u53f7','VID-0001'],['\u76f8\u5bf9\u5730\u5740','\u76f8\u5bf9\u4e8e\u4ed3\u5e93\u6839\u76ee\u5f55\u7684\u7d20\u6750\u4f4d\u7f6e','\u4f7f\u7528\u6b63\u659c\u6760\uff0c\u4fdd\u7559\u539f\u59cb\u6587\u4ef6\u540d','reference/mov/...'],['\u5206\u6790\u8f93\u51fa\u76ee\u5f55','\u8be5\u89c6\u9891\u7684\u7ed3\u679c\u76ee\u5f55','\u653e\u5728 reference/analysis/mov-output \u4e0b','reference/analysis/mov-output/01_...'],['\u8bc1\u636e\u7b49\u7ea7','\u5206\u6790\u7ed3\u679c\u7684\u4e8b\u5b9e\u6216\u63a8\u65ad\u5c42\u7ea7','L0 \u5a92\u4f53\u4e8b\u5b9e\uff0cL1 \u753b\u9762\uff0cL2 \u8f68\u8ff9\uff0cL3 \u8bed\u4e49\uff0cL4 \u4f5c\u8005\u89e3\u91ca','L0/L1'],['\u5206\u6790\u72b6\u6001','\u5206\u6790\u662f\u5426\u5b8c\u6210\u6216\u9700\u8981\u4eba\u5de5\u590d\u6838','\u5df2\u5b8c\u6210\u3001\u5f85\u4eba\u5de5\u3001\u5931\u8d25','\u5f85\u4eba\u5de5'],['\u5907\u6ce8','\u9650\u5236\u3001\u4e0b\u4e00\u6b65\u6216\u6765\u6e90\u8bf4\u660e','\u8bb0\u5f55\u53ef\u590d\u6838\u7684\u4fe1\u606f','\u8eab\u4efd\u906e\u6321\u9700\u4eba\u5de5\u786e\u8ba4']]
for r,vals in enumerate(fields,3): g.write_row(r,0,vals,body); g.set_row(r,30)
for col,width in {'A':18,'B':34,'C':42,'D':32}.items(): g.set_column(f'{col}:{col}',width)
wb.close(); print(path)
