import { useState, useEffect } from "react";
import { getPlanDetails } from "../../../api/api";

export function useAssignedUsersMap(planId, planProcedures) {
  const [assignedUsersMap, setAssignedUsersMap] = useState({});
  useEffect(() => {
    (async () => {
      const assignedMap = {};
      for (const p of planProcedures) {
        if (!p.isNewlyAdded) {
          const assigned = await getPlanDetails(planId, p.procedureId);
          assignedMap[p.procedureId] = assigned.map(u => ({ label: u.user.name, value: u.userId }));
        }
      }
      setAssignedUsersMap(assignedMap);
    })();
  }, [planId, planProcedures]);
  return [assignedUsersMap, setAssignedUsersMap];
}
