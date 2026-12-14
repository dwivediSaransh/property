import sys,unittest
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from synthetic_analytics import percentile,metrics,monthly_document_counts
class ReferenceTests(unittest.TestCase):
 def test_mean_median_percentiles(self):
  rows=[{'eligible':True,'consideration_inr':x*100,'area':100} for x in range(1,11)]
  m=metrics(rows)
  self.assertEqual(m['n'],10)
  self.assertEqual(m['median'],5.5)
  self.assertEqual(m['mean'],5.5)
  self.assertEqual(m['p25'],3.25)
  self.assertEqual(m['p75'],7.75)
 def test_thin_suppression(self):
  r=metrics([{'eligible':True,'consideration_inr':100,'area':10}])
  self.assertEqual(r['state'],'THIN');self.assertIsNone(r['median'])
 def test_non_sale_exclusion(self):
  r=metrics([{'eligible':False,'consideration_inr':10000000,'area':10}]*10)
  self.assertEqual(r['n'],0)
 def test_dedup_monthly_registered_documents(self):
  x={'eligible':True,'source':'SIM','sro':'S','year':2026,'doc_no':'123','registration_date':'2026-04-03'}
  self.assertEqual(monthly_document_counts([x,x]),{'2026-04':1})
 def test_null_on_empty_percentile(self):self.assertIsNone(percentile([],.5))
if __name__=='__main__':unittest.main()
