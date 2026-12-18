import json
from pathlib import Path
import xlsxwriter
root=Path(r'D:\codex\newfresh')
out=root/'reference/analysis/mov-output'
run=out/'01_阿尔法vs伞_BV1JZ4y1G742'
meta=json.loads((run/'metadata.json').read_text(encoding='utf-8'))
video=next(s for s in meta['probe']['streams'] if s['codec_type']=='video')
audio=next((s for s in meta['probe']['streams'] if s['codec_type']=='audio'),None)
fmt=meta['probe']['format']
path=out/'视频分析索引.xlsx'
wb=xlsxwriter.Workbook(str(path))
wb.set_properties({'title':'FlashManFight 视频分析索引 1.0','subject':'视频分析维护表','author':'FlashManFight'})
blue='#1F4E78'; green='#548235'; gray='#7F7F7F'; lightblue='#D9EAF7'; lightgreen='#E2F0D9'
title=wb.add_format({'bold':True,'font_color':'white','bg_color':blue,'font_size':14,'align':'left','valign':'vcenter'})
subtitle=wb.add_format({'italic':True,'font_color':'#666666','valign':'vcenter'})
header=wb.add_format({'bold':True,'font_color':'white','bg_color':'#5B9BD5','align':'center','valign':'vcenter','text_wrap':True,'border':1,'border_color':'#B7C9D6'})
body=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#D9E2F3'})
number=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#D9E2F3','num_format':'0.00'})
rec_header=wb.add_format({'bold':True,'font_color':'white','bg_color':'#70AD47','align':'center','valign':'vcenter','text_wrap':True,'border':1,'border_color':'#A9D18E'})
rec_body=wb.add_format({'valign':'vcenter','text_wrap':True,'border':1,'border_color':'#E2F0D9'})
guide_header=wb.add_format({'bold':True,'font_color':'white','bg_color':gray,'align':'center','valign':'vcenter','text_wrap':True,'border':1})
ws=wb.add_worksheet('视频索引'); ws.hide_gridlines(2); ws.set_tab_color(blue)
ws.merge_range('A1:L1','FlashManFight 视频分析索引 1.0',title); ws.set_row(0,26)
ws.merge_range('A2:L2','维护目录：reference/mov/B站火柴人HyunsDojo。相对地址以仓库根目录为基准。',subtitle); ws.set_row(1,22)
headers=['视频ID','视频名称','相对地址','分析状态','分析输出目录','时长（秒）','帧率','分辨率','视频编码','音频','分析日期','备注']
ws.write_row('A4',headers,header); ws.set_row(3,34)
row=['VID-0001',meta['video_name'],meta['source_relative'],'已分析','reference/analysis/mov-output/01_阿尔法vs伞_BV1JZ4y1G742',float(fmt['duration']),video.get('avg_frame_rate') or video.get('r_frame_rate'),f"{video['width']}×{video['height']}",video['codec_name'],f"有音频 / {audio['codec_name']}" if audio else '无音频','2026-12-17','首个视频，完成媒体事实、全帧指标、概览图和逐帧导出']
for c,v in enumerate(row): ws.write(4,c,v,number if c==5 else body)
ws.set_row(4,44); ws.autofilter('A4:L5'); ws.freeze_panes(4,0)
for col,width in {'A':14,'B':42,'C':58,'D':12,'E':48,'F':12,'G':18,'H':18,'I':18,'J':18,'K':14,'L':42}.items(): ws.set_column(f'{col}:{col}',width)
rs=wb.add_worksheet('分析记录'); rs.hide_gridlines(2); rs.set_tab_color(green)
rs.merge_range('A1:I1','视频分析记录 1.0',title); rs.set_row(0,26)
rs.merge_range('A2:I2','每条记录对应一个可追溯分析结果或待复核事项。',subtitle); rs.set_row(1,22)
rheaders=['分析ID','视频ID','阶段','结果文件','分析内容','状态','证据等级','执行者','备注']; rs.write_row('A4',rheaders,rec_header); rs.set_row(3,34)
records=[['AN-0001','VID-0001','媒体事实','metadata.json','ffprobe 流、编码、分辨率、帧率、时长和音频信息','已完成','L0','自动','原始视频只读'],['AN-0002','VID-0001','时间与运动','frame_metrics.csv','24 FPS 全帧解码，记录亮度、黑白比例和相邻帧差','已完成','L0/L1','自动','用于筛选镜头和高运动区间'],['AN-0003','VID-0001','时间概览','overview.png','2 FPS 八格概览图，用于人工定位动作段','已完成','L1','人工复核','需继续标注镜头和角色区间'],['AN-0004','VID-0001','逐帧复核','frames/','全片 252 帧 JPEG，供身份、遮挡、武器和接触标注','已完成','L1/L2','人工复核','下一步建立实体和事件标注'],['AN-0005','VID-0001','动作语义','analysis_summary.md','定义首轮复核重点和自动指标限制','待人工','L3/L4','待指定','需要继续记录动作单元和结果事件']]
for r,vals in enumerate(records,4):
    rs.write_row(r,0,vals,rec_body); rs.set_row(r,34)
rs.autofilter('A4:I9'); rs.freeze_panes(4,0)
for col,width in {'A':14,'B':12,'C':18,'D':34,'E':58,'F':14,'G':14,'H':14,'I':38}.items(): rs.set_column(f'{col}:{col}',width)
g=wb.add_worksheet('字段说明'); g.hide_gridlines(2); g.set_tab_color(gray); g.merge_range('A1:D1','字段说明',title); g.set_row(0,26)
g.write_row('A3',['字段','含义','填写规则','示例'],guide_header); g.set_row(2,30)
fields=[['视频ID','视频的稳定索引','新增视频递增编号','VID-0001'],['相对地址','相对于仓库根目录的素材位置','使用正斜杠，保留原始文件名','reference/mov/...'],['分析输出目录','该视频的结果目录','放在 reference/analysis/mov-output 下','reference/analysis/mov-output/01_...'],['证据等级','分析结果的事实或推断层级','L0 媒体事实，L1 画面，L2 轨迹，L3 语义，L4 作者解释','L0/L1'],['分析状态','分析是否完成或需要人工复核','已完成、待人工、失败','待人工'],['备注','限制、下一步或来源说明','记录可复核的信息','身份遮挡需人工确认']]
for r,vals in enumerate(fields,3): g.write_row(r,0,vals,body); g.set_row(r,30)
for col,width in {'A':18,'B':34,'C':42,'D':32}.items(): g.set_column(f'{col}:{col}',width)
wb.close()
print(path)
